using FishyClient.Core;

namespace FishyClient.Features.Player.DamageOverride
{
    internal static class LocalDamage
    {
        internal static DamageOverrideFeature ResolveFor(Attachments attachments)
        {
            var feature = ResolveActive();
            if (feature == null || !(bool)attachments || !(bool)attachments.Weapon)
            {
                return null;
            }

            return ResolveForHolder(attachments.Weapon.Holder, feature);
        }

        internal static DamageOverrideFeature ResolveForShooter(global::Player shooter)
        {
            var feature = ResolveActive();
            return feature == null ? null : ResolveForHolder(shooter, feature);
        }

        private static DamageOverrideFeature ResolveForHolder(global::Player holder, DamageOverrideFeature feature)
        {
            var localPlayer = GameState.LocalPlayer;
            return localPlayer != null && holder == localPlayer ? feature : null;
        }

        private static DamageOverrideFeature ResolveActive()
        {
            var feature = FeatureRegistry.Resolve<DamageOverrideFeature>();
            return feature != null && feature.IsActive ? feature : null;
        }
    }
}
