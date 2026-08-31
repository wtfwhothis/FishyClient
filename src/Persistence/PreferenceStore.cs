using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Options;
using MelonLoader;

namespace FishyClient.Persistence
{
    public sealed class PreferenceStore
    {
        private const string CategoryPrefix = "FishyClient_";

        private readonly Dictionary<ValueOption, MelonPreferences_Entry> _entries =
            new Dictionary<ValueOption, MelonPreferences_Entry>();

        private bool _isLoading;

        public void Bind(IReadOnlyList<Feature> features)
        {
            _isLoading = true;

            foreach (var feature in features)
            {
                var category = MelonPreferences.CreateCategory(CategoryPrefix + feature.Id, feature.Id);

                foreach (var option in feature.Options)
                {
                    if (!(option is ValueOption valueOption) || !valueOption.IsPersistent)
                    {
                        continue;
                    }

                    BindOption(category, valueOption);
                }
            }

            _isLoading = false;
        }

        public void Save()
        {
            MelonPreferences.Save();
        }

        private void BindOption(MelonPreferences_Category category, ValueOption option)
        {
            MelonPreferences_Entry entry;

            if (option.ValueType == typeof(bool))
            {
                entry = category.CreateEntry(option.Id, (bool)option.BoxedValue);
            }
            else if (option.ValueType == typeof(float))
            {
                entry = category.CreateEntry(option.Id, (float)option.BoxedValue);
            }
            else
            {
                entry = category.CreateEntry(option.Id, (int)option.BoxedValue);
            }

            option.BoxedValue = entry.BoxedValue;
            _entries[option] = entry;
            option.Changed += () => Persist(option);
        }

        private void Persist(ValueOption option)
        {
            if (_isLoading || !_entries.TryGetValue(option, out var entry))
            {
                return;
            }

            entry.BoxedValue = option.BoxedValue;
        }
    }
}
