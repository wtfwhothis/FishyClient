using FishyClient.Core;
using FishyClient.Options;
using HarmonyLib;

namespace FishyClient.Features.Player.Reach
{
    public sealed class ReachFeature : Feature
    {
        private static readonly AccessTools.FieldRef<PlayerHolding, float> GrabRangeField =
            AccessTools.FieldRefAccess<PlayerHolding, float>("_grabRange");

        private static readonly AccessTools.FieldRef<PlayerHolding, float> GrabRadiusField =
            AccessTools.FieldRefAccess<PlayerHolding, float>("_grabRadius");

        private PlayerHolding _overridden;
        private float _originalRange;
        private float _originalRadius;

        public ReachFeature()
        {
            GrabRange = Register(new FloatOption("grabRange", 3f, 1f, 30f));
            GrabRange.Suffix = "m";

            GrabRadius = Register(new FloatOption("grabRadius", 0.5f, 0.1f, 5f));
        }

        public FloatOption GrabRange { get; }

        public FloatOption GrabRadius { get; }

        public override string Id => "reach";

        public override FeatureCategory Category => FeatureCategory.Player;

        public override void Tick()
        {
            if (!IsActive)
            {
                RestoreOriginals();
                return;
            }

            var localPlayer = GameState.LocalPlayer;
            var holding = localPlayer != null ? localPlayer.Holding : null;
            if (!(bool)holding)
            {
                RestoreOriginals();
                return;
            }

            if (_overridden != holding)
            {
                RestoreOriginals();
                _overridden = holding;
                _originalRange = GrabRangeField(holding);
                _originalRadius = GrabRadiusField(holding);
            }

            GrabRangeField(holding) = GrabRange.Value;
            GrabRadiusField(holding) = GrabRadius.Value;
        }

        protected override void OnDeactivated()
        {
            RestoreOriginals();
        }

        private void RestoreOriginals()
        {
            if ((bool)_overridden)
            {
                GrabRangeField(_overridden) = _originalRange;
                GrabRadiusField(_overridden) = _originalRadius;
            }

            _overridden = null;
        }
    }
}
