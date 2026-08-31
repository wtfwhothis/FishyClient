using System.Collections.Generic;
using System.Linq;
using FishyClient.Core;
using FishyClient.Options;
using MelonLoader;

namespace FishyClient.Localization
{
    public static class LocalizationAudit
    {
        public static void Report(IReadOnlyList<Feature> features, MelonLogger.Instance logger)
        {
            var missing = new List<string>();

            foreach (var feature in features)
            {
                Probe(feature.NameKey, missing);

                foreach (var option in feature.Options)
                {
                    if (option.Id == "enabled" || option.Id == "toggleKey")
                    {
                        continue;
                    }

                    Probe(option.LabelKey, missing);

                    if (option is ChoiceOption choice)
                    {
                        foreach (var choiceKey in choice.ChoiceKeys)
                        {
                            Probe(choiceKey, missing);
                        }
                    }
                }
            }

            if (missing.Count == 0)
            {
                return;
            }

            logger.Warning($"Missing localization keys ({missing.Count}): {string.Join(", ", missing.Take(20).ToArray())}");
        }

        private static void Probe(string key, ICollection<string> missing)
        {
            if (!Strings.Has(key))
            {
                missing.Add(key);
            }
        }
    }
}
