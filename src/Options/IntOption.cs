using System;
using UnityEngine;

namespace FishyClient.Options
{
    public sealed class IntOption : ValueOption
    {
        private int _value;

        public IntOption(string id, int defaultValue, int minimum, int maximum)
            : base(id)
        {
            Minimum = minimum;
            Maximum = maximum;
            DefaultValue = defaultValue;
            _value = Mathf.Clamp(defaultValue, minimum, maximum);
        }

        public int Minimum { get; }

        public int Maximum { get; }

        public int DefaultValue { get; }

        public string Suffix { get; set; } = string.Empty;

        public int Value
        {
            get => _value;
            set
            {
                var clamped = Mathf.Clamp(value, Minimum, Maximum);
                if (_value == clamped)
                {
                    return;
                }

                _value = clamped;
                RaiseChanged();
            }
        }

        public float Normalized => Maximum == Minimum
            ? 0f
            : Mathf.InverseLerp(Minimum, Maximum, _value);

        public override Type ValueType => typeof(int);

        public override object BoxedValue
        {
            get => _value;
            set => Value = Convert.ToInt32(value);
        }

        public string DisplayValue => _value.ToString() + Suffix;
    }
}
