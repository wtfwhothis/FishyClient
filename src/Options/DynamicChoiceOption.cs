using System;
using System.Collections.Generic;
using UnityEngine;

namespace FishyClient.Options
{
    public sealed class DynamicChoiceOption : ValueOption
    {
        private readonly Func<IReadOnlyList<string>> _provider;
        private int _index;

        public DynamicChoiceOption(string id, Func<IReadOnlyList<string>> provider)
            : base(id)
        {
            _provider = provider;
            IsPersistent = false;
        }

        public IReadOnlyList<string> Choices => _provider();

        public int Count => Choices.Count;

        public int Index
        {
            get => Mathf.Clamp(_index, 0, Math.Max(0, Count - 1));
            set
            {
                var clamped = Mathf.Clamp(value, 0, Math.Max(0, Count - 1));
                if (_index == clamped)
                {
                    return;
                }

                _index = clamped;
                RaiseChanged();
            }
        }

        public string SelectedLabel
        {
            get
            {
                var choices = Choices;
                return choices.Count == 0 ? string.Empty : choices[Mathf.Clamp(_index, 0, choices.Count - 1)];
            }
        }

        public override Type ValueType => typeof(int);

        public override object BoxedValue
        {
            get => Index;
            set => Index = Convert.ToInt32(value);
        }

        public void Cycle(int direction)
        {
            var count = Count;
            if (count == 0)
            {
                return;
            }

            var next = (Index + direction) % count;
            if (next < 0)
            {
                next += count;
            }

            Index = next;
        }
    }
}
