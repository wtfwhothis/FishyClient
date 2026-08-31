using FishyClient.Core;

namespace FishyClient.Features.Player.Movement
{
    internal static class LocalMovement
    {
        internal static MovementFeature ResolveFor(PlayerMovement movement)
        {
            var feature = FeatureRegistry.Resolve<MovementFeature>();
            if (feature == null || !feature.IsActive)
            {
                return null;
            }

            var localPlayer = GameState.LocalPlayer;
            if (localPlayer == null || localPlayer.Movement != movement)
            {
                return null;
            }

            return feature;
        }
    }
}
