using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Visuals.DisableHeadBob
{
    [HarmonyPatch(typeof(PlayerCamera), "HeadBobbing")]
    internal static class HeadBobbingPatch
    {
        private static readonly AccessTools.FieldRef<PlayerCamera, Vector3> BobPos =
            AccessTools.FieldRefAccess<PlayerCamera, Vector3>("_bobPos");

        private static readonly AccessTools.FieldRef<PlayerCamera, Vector3> DelayedBobPos =
            AccessTools.FieldRefAccess<PlayerCamera, Vector3>("_delayedBobPos");

        private static bool Prefix(PlayerCamera __instance)
        {
            var feature = FeatureRegistry.Resolve<DisableHeadBobFeature>();
            if (feature == null || !feature.IsActive)
            {
                return true;
            }

            if (!GameState.TryGetLocalPlayer(out var local) || local.Camera != __instance)
            {
                return true;
            }

            BobPos(__instance) = Vector3.zero;
            DelayedBobPos(__instance) = Vector3.zero;
            return false;
        }
    }
}