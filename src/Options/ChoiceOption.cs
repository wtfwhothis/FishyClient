using System;
using UnityEngine;

namespace FishyClient.Options
{
    public sealed class ChoiceOption : ValueOption
    {
        private int _index;

        public ChoiceOption(string id, int defaultIndex, params string[] choiceKeys)
            : base(id)
        {
            ChoiceKeys = choiceKeys;
            DefaultIndex = defaultIndex;
            _index = Mathf.Clamp(defaultIndex, 0, Math.Max(0, choiceKeys.Length - 1));
        }

        public string[] ChoiceKeys { get; }

        public int DefaultIndex { get; }

        public int Index
        {
            get => _index;
            set
            {
                var clamped = Mathf.Clamp(value, 0, Math.Max(0, ChoiceKeys.Length - 1));
                if (_index == clamped)
                {
                    return;
                }

                _index = clamped;
                RaiseChanged();
            }
        }

        public string SelectedKey => ChoiceKeys.Length == 0 ? string.Empty : ChoiceKeys[_index];

        public override Type ValueType => typeof(int);

        public override object BoxedValue
        {
            get => _index;
            set => Index = Convert.ToInt32(value);
        }

        public void Cycle(int direction)
        {
            if (ChoiceKeys.Length == 0)
            {
                return;
            }

            var next = (_index + direction) % ChoiceKeys.Length;
            if (next < 0)
            {
                next += ChoiceKeys.Length;
            }

            Index = next;
        }
    }
}
