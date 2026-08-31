using System.Collections.Generic;
using FishyClient.Options;
using UnityEngine.InputSystem;

namespace FishyClient.Core
{
    public abstract class Feature
    {
        private readonly List<Option> _options = new List<Option>();

        protected Feature(bool enabledByDefault = false)
        {
            Enabled = Register(new BoolOption("enabled", enabledByDefault));
            Enabled.Changed += HandleEnabledChanged;
        }

        public abstract string Id { get; }

        public abstract FeatureCategory Category { get; }

        public virtual FeatureScope Scope => FeatureScope.Client;

        public virtual bool IsToggleable => true;

        public BoolOption Enabled { get; }

        public KeyOption ToggleKey { get; private set; }

        public IReadOnlyList<Option> Options => _options;

        public string NameKey => $"feature.{Id}";

        public string DescriptionKey => $"feature.{Id}.description";

        public bool IsSupported => Scope == FeatureScope.Client || GameState.IsHost;

        public bool IsActive => Enabled.Value && IsSupported;

        internal void BindOwnership()
        {
            if (IsToggleable)
            {
                ToggleKey = Register(new KeyOption("toggleKey", Key.None));
            }
            else
            {
                Enabled.IsPersistent = false;
                Enabled.Value = true;
            }

            foreach (var option in _options)
            {
                option.OwnerId = Id;
            }
        }

        protected T Register<T>(T option)
            where T : Option
        {
            _options.Add(option);
            return option;
        }

        public virtual void OnInitialized()
        {
        }

        public virtual void Tick()
        {
        }

        public virtual void DrawOverlay()
        {
        }

        protected virtual void OnActivated()
        {
        }

        protected virtual void OnDeactivated()
        {
        }

        private void HandleEnabledChanged()
        {
            if (Enabled.Value)
            {
                OnActivated();
            }
            else
            {
                OnDeactivated();
            }
        }
    }
}
