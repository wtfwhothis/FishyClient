using System;
using UnityEngine.InputSystem;

namespace FishyClient.Options
{
    public sealed class KeyOption : ValueOption
    {
        private Key _value;

        public KeyOption(string id, Key defaultValue)
            : base(id)
        {
            _value = defaultValue;
            DefaultValue = defaultValue;
        }

        public Key DefaultValue { get; }

        public Key Value
        {
            get => _value;
            set
            {
                if (_value == value)
                {
                    return;
                }

                _value = value;
                RaiseChanged();
            }
        }

        public override Type ValueType => typeof(int);

        public override object BoxedValue
        {
            get => (int)_value;
            set => Value = (Key)Convert.ToInt32(value);
        }

        public string DisplayValue => _value == Key.None ? "—" : _value.ToString();
    }
}
