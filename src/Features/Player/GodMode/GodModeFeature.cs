using FishyClient.Core;

namespace FishyClient.Features.Player.GodMode
{
    public sealed class GodModeFeature : Feature
    {
        private bool _applied;

        public override string Id => "godMode";

        public override FeatureCategory Category => FeatureCategory.Player;

        public override FeatureScope Scope => FeatureScope.Host;

        public override void Tick()
        {
            ApplyDesiredState();
        }

        protected override void OnActivated()
        {
            ApplyDesiredState();
        }

        protected override void OnDeactivated()
        {
            ApplyDesiredState();
        }

        private void ApplyDesiredState()
        {
            var desired = IsActive;
            if (!desired && !_applied)
            {
                return;
            }

            if (PlayerManager.InGodMode != desired)
            {
                PlayerManager.ToggleGodMode();
            }

            _applied = desired;
        }
    }
}
