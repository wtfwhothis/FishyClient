using System;

namespace FishyClient.Options
{
    public sealed class BoolOption : ValueOption
    {
        private bool _value;

        public BoolOption(string id, bool defaultValue = false)
            : base(id)
        {
            _value = defaultValue;
            DefaultValue = defaultValue;
        }

        public bool DefaultValue { get; }

        public bool Value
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

        public override Type ValueType => typeof(bool);

        public override object BoxedValue
        {
            get => _value;
            set => Value = Convert.ToBoolean(value);
        }

        public void Toggle()
        {
            Value = !Value;
        }
    }
}
