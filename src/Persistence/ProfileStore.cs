using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using FishyClient.Core;
using FishyClient.Options;
using MelonLoader.Utils;

namespace FishyClient.Persistence
{
    public static class ProfileStore
    {
        private const string Extension = ".txt";

        private static string Directory => Path.Combine(MelonEnvironment.UserDataDirectory, "FishyClient", "Profiles");

        public static IReadOnlyList<string> List()
        {
            if (!System.IO.Directory.Exists(Directory))
            {
                return Array.Empty<string>();
            }

            return System.IO.Directory.GetFiles(Directory, "*" + Extension)
                .Select(Path.GetFileNameWithoutExtension)
                .OrderBy(name => name)
                .ToList();
        }

        public static void Save(string name)
        {
            System.IO.Directory.CreateDirectory(Directory);

            var lines = new List<string>();
            foreach (var feature in FeatureRegistry.All)
            {
                foreach (var option in feature.Options)
                {
                    if (!(option is ValueOption valueOption) || !valueOption.IsPersistent)
                    {
                        continue;
                    }

                    lines.Add(feature.Id + "." + option.Id + "=" + Serialize(valueOption));
                }
            }

            File.WriteAllLines(PathFor(name), lines);
        }

        public static bool Load(string name)
        {
            var path = PathFor(name);
            if (!File.Exists(path))
            {
                return false;
            }

            var values = new Dictionary<string, string>();
            foreach (var line in File.ReadAllLines(path))
            {
                var separator = line.IndexOf('=');
                if (separator > 0)
                {
                    values[line.Substring(0, separator)] = line.Substring(separator + 1);
                }
            }

            foreach (var feature in FeatureRegistry.All)
            {
                foreach (var option in feature.Options)
                {
                    if (!(option is ValueOption valueOption) || !valueOption.IsPersistent)
                    {
                        continue;
                    }

                    if (values.TryGetValue(feature.Id + "." + option.Id, out var raw))
                    {
                        Deserialize(valueOption, raw);
                    }
                }
            }

            return true;
        }

        public static bool Delete(string name)
        {
            var path = PathFor(name);
            if (!File.Exists(path))
            {
                return false;
            }

            File.Delete(path);
            return true;
        }

        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name)
                   && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
        }

        private static string PathFor(string name)
        {
            return Path.Combine(Directory, name.Trim() + Extension);
        }

        private static string Serialize(ValueOption option)
        {
            var value = option.BoxedValue;
            return value is float number
                ? number.ToString("R", CultureInfo.InvariantCulture)
                : Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private static void Deserialize(ValueOption option, string raw)
        {
            if (option.ValueType == typeof(bool) && bool.TryParse(raw, out var flag))
            {
                option.BoxedValue = flag;
            }
            else if (option.ValueType == typeof(float)
                     && float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
            {
                option.BoxedValue = number;
            }
            else if (option.ValueType == typeof(int) && int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer))
            {
                option.BoxedValue = integer;
            }
        }
    }
}
