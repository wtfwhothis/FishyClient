using FishyClient.Core;

namespace FishyClient.Features.Player.RapidFire
{
    internal static class LocalWeapon
    {
        internal static RapidFireFeature ResolveFor(Weapon weapon)
        {
            var feature = FeatureRegistry.Resolve<RapidFireFeature>();
            if (feature == null || !feature.IsActive || !(bool)weapon)
            {
                return null;
            }

            var localPlayer = GameState.LocalPlayer;
            return localPlayer != null && weapon.Holder == localPlayer ? feature : null;
        }
    }
}
