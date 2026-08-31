using FishyClient.Core;

namespace FishyClient.Features.Player.RecoilControl
{
    internal static class LocalRecoil
    {
        internal static RecoilControlFeature ResolveFor(Weapon weapon)
        {
            var feature = ResolveActive();
            if (feature == null || !(bool)weapon)
            {
                return null;
            }

            var localPlayer = GameState.LocalPlayer;
            return localPlayer != null && weapon.Holder == localPlayer ? feature : null;
        }

        internal static RecoilControlFeature ResolveForCamera(PlayerCamera camera)
        {
            var feature = ResolveActive();
            if (feature == null)
            {
                return null;
            }

            var localPlayer = GameState.LocalPlayer;
            return localPlayer != null && localPlayer.Camera == camera ? feature : null;
        }

        internal static RecoilControlFeature ResolveForToolMovement(PlayerToolMovement toolMovement)
        {
            var feature = ResolveActive();
            if (feature == null)
            {
                return null;
            }

            var localPlayer = GameState.LocalPlayer;
            return localPlayer != null && localPlayer.ToolMovement == toolMovement ? feature : null;
        }

        private static RecoilControlFeature ResolveActive()
        {
            var feature = FeatureRegistry.Resolve<RecoilControlFeature>();
            return feature != null && feature.IsActive ? feature : null;
        }
    }
}
