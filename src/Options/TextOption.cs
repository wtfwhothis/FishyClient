using System;

namespace FishyClient.Options
{
    public sealed class TextOption : ValueOption
    {
        private string _value;

        public TextOption(string id, string defaultValue = "")
            : base(id)
        {
            _value = defaultValue ?? string.Empty;
            DefaultValue = _value;
            IsPersistent = false;
        }

        public string DefaultValue { get; }

        public string Placeholder { get; set; } = string.Empty;

        public string Value
        {
            get => _value;
            set
            {
                var next = value ?? string.Empty;
                if (_value == next)
                {
                    return;
                }

                _value = next;
                RaiseChanged();
            }
        }

        public override Type ValueType => typeof(string);

        public override object BoxedValue
        {
            get => _value;
            set => Value = value as string ?? string.Empty;
        }
    }
}
