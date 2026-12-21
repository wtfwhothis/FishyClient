using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Visuals.ScreenShake
{
    [HarmonyPatch(typeof(PlayerCamera), "SetShakePos")]
    internal static class SetShakePosPatch
    {
        private static readonly AccessTools.FieldRef<PlayerCamera, Vector2> ShakePos =
            AccessTools.FieldRefAccess<PlayerCamera, Vector2>("<ShakePos>k__BackingField");

        private static bool Prefix(PlayerCamera __instance)
        {
            var feature = FeatureRegistry.Resolve<DisableScreenShakeFeature>();
            if (feature == null || !feature.IsActive)
            {
                return true;
            }

            if (!GameState.TryGetLocalPlayer(out var local) || local.Camera != __instance)
            {
                return true;
            }

            ShakePos(__instance) = Vector2.zero;
            return false;
        }
    }
}