using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.SeagullRide
{
    [HarmonyPatch(typeof(PlayerMovement), "FixedUpdate")]
    internal static class SeagullRidePatch
    {
        private static void Postfix(PlayerMovement __instance)
        {
            var feature = FeatureRegistry.Resolve<SeagullRideFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            var local = GameState.LocalPlayer;
            if (!(bool)local || local.Movement != __instance)
            {
                return;
            }

            var mount = feature.Mount;
            if (!(bool)mount)
            {
                return;
            }

            __instance.Teleport(mount.transform.position + Vector3.up * feature.HeightOffset.Value, instant: true);
        }
    }
}
