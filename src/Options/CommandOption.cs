using System;

namespace FishyClient.Options
{
    public sealed class CommandOption : Option
    {
        private readonly Action _action;

        public CommandOption(string id, Action action)
            : base(id)
        {
            _action = action;
        }

        public Func<bool> EnabledWhen { get; set; }

        public bool IsExecutable => EnabledWhen == null || EnabledWhen();

        public void Execute()
        {
            if (IsExecutable)
            {
                _action();
            }
        }
    }
}
