using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Visuals.ThirdPerson
{
    [HarmonyPatch(typeof(PlayerCamera), "SetCamPosRot")]
    internal static class CamPosRotPatch
    {
        private const float ProbeRadius = 0.25f;

        private static void Postfix(PlayerCamera __instance)
        {
            var feature = FeatureRegistry.Resolve<ThirdPersonFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            if (!GameState.TryGetLocalPlayer(out var local) || local.Camera != __instance)
            {
                return;
            }

            var camera = __instance.CamTransform;
            if (!(bool)camera)
            {
                return;
            }

            var pivot = camera.position + Vector3.up * feature.Height.Value;
            var direction = -camera.forward;
            var distance = feature.Distance.Value;

            if (feature.Collide.Value && Physics.SphereCast(
                    pivot,
                    ProbeRadius,
                    direction,
                    out var hit,
                    distance,
                    GameInfo.LevelLayer,
                    QueryTriggerInteraction.Ignore))
            {
                distance = hit.distance;
            }

            camera.position = pivot + direction * distance;
        }
    }
}
