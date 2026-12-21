using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Visuals.CameraSway
{
    [HarmonyPatch(typeof(PlayerCamera), "HeadRot")]
    internal static class HeadRotPatch
    {
        private static readonly AccessTools.FieldRef<PlayerCamera, Vector3> MoveRot =
            AccessTools.FieldRefAccess<PlayerCamera, Vector3>("_moveRot");

        private static bool Prefix(PlayerCamera __instance)
        {
            var feature = FeatureRegistry.Resolve<DisableCameraSwayFeature>();
            if (feature == null || !feature.IsActive)
            {
                return true;
            }

            if (!GameState.TryGetLocalPlayer(out var local) || local.Camera != __instance)
            {
                return true;
            }

            MoveRot(__instance) = Vector3.zero;
            return false;
        }
    }
}