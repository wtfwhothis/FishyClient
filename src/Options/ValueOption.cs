using System;

namespace FishyClient.Options
{
    public abstract class ValueOption : Option
    {
        protected ValueOption(string id)
            : base(id)
        {
        }

        public event Action Changed;

        public bool IsPersistent { get; set; } = true;

        public abstract Type ValueType { get; }

        public abstract object BoxedValue { get; set; }

        protected void RaiseChanged()
        {
            Changed?.Invoke();
        }
    }
}
