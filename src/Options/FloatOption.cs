using System;
using UnityEngine;

namespace FishyClient.Options
{
    public sealed class FloatOption : ValueOption
    {
        private float _value;

        public FloatOption(string id, float defaultValue, float minimum, float maximum, string format = "0.##")
            : base(id)
        {
            Minimum = minimum;
            Maximum = maximum;
            Format = format;
            DefaultValue = defaultValue;
            _value = Mathf.Clamp(defaultValue, minimum, maximum);
        }

        public float Minimum { get; }

        public float Maximum { get; }

        public string Format { get; }

        public float DefaultValue { get; }

        public string Suffix { get; set; } = string.Empty;

        public float Value
        {
            get => _value;
            set
            {
                var clamped = Mathf.Clamp(value, Minimum, Maximum);
                if (Mathf.Approximately(_value, clamped))
                {
                    return;
                }

                _value = clamped;
                RaiseChanged();
            }
        }

        public float Normalized => Mathf.Approximately(Maximum, Minimum)
            ? 0f
            : Mathf.InverseLerp(Minimum, Maximum, _value);

        public override Type ValueType => typeof(float);

        public override object BoxedValue
        {
            get => _value;
            set => Value = Convert.ToSingle(value);
        }

        public string DisplayValue => _value.ToString(Format) + Suffix;
    }
}
