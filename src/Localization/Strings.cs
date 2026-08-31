using System.Collections.Generic;
using System.Linq;
using FishyClient.Localization.Locales;

namespace FishyClient.Localization
{
    public static class Strings
    {
        private static readonly ILocale Fallback = new EnglishLocale();

        private static readonly List<ILocale> Available = new List<ILocale>
        {
            Fallback,
            new FrenchLocale(),
        };

        private static ILocale _active = Fallback;

        public static IReadOnlyList<ILocale> Locales => Available;

        public static string ActiveCode => _active.Code;

        public static void Activate(string code)
        {
            _active = Available.FirstOrDefault(locale => locale.Code == code) ?? Fallback;
        }

        public static void ActivateAt(int index)
        {
            _active = index >= 0 && index < Available.Count ? Available[index] : Fallback;
        }

        public static string Get(string key)
        {
            if (_active.Entries.TryGetValue(key, out var localized))
            {
                return localized;
            }

            return Fallback.Entries.TryGetValue(key, out var fallback) ? fallback : key;
        }

        public static string Format(string key, params object[] arguments)
        {
            return string.Format(Get(key), arguments);
        }

        public static bool Has(string key)
        {
            return _active.Entries.ContainsKey(key) || Fallback.Entries.ContainsKey(key);
        }
    }
}
