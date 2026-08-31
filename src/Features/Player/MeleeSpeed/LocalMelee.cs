using FishyClient.Core;

namespace FishyClient.Features.Player.MeleeSpeed
{
    internal static class LocalMelee
    {
        internal static MeleeSpeedFeature ResolveFor(Melee melee)
        {
            var feature = FeatureRegistry.Resolve<MeleeSpeedFeature>();
            if (feature == null || !feature.IsActive || !(bool)melee)
            {
                return null;
            }

            var localPlayer = GameState.LocalPlayer;
            return localPlayer != null && melee.Holder == localPlayer ? feature : null;
        }
    }
}
