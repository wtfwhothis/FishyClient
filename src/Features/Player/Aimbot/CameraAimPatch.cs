using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Player.Aimbot
{
    [HarmonyPatch(typeof(PlayerCamera), "SetCamPosRot")]
    internal static class CameraAimPatch
    {
        private const float SlowestTimeConstant = 0.5f;

        private static readonly AccessTools.FieldRef<PlayerCamera, Vector3> Rotation =
            AccessTools.FieldRefAccess<PlayerCamera, Vector3>("_rot");

        private static void Prefix(PlayerCamera __instance)
        {
            var feature = FeatureRegistry.Resolve<AimbotFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            if (!GameState.TryGetLocalPlayer(out var local) || local.Camera != __instance || local.BlockInputs)
            {
                return;
            }

            if (feature.RequireWeapon.Value && !HoldsWeapon(local))
            {
                return;
            }

            var view = __instance.CamTransform;
            if (!(bool)view)
            {
                return;
            }

            if (!AimTargets.TryResolve(
                    feature.Target.Index,
                    feature.MaxDistance.Value,
                    feature.FieldOfView.Value,
                    feature.VisibleOnly.Value,
                    out var aimPoint))
            {
                return;
            }

            var offset = aimPoint - view.position;
            if (offset.sqrMagnitude <= Mathf.Epsilon)
            {
                return;
            }

            var desired = Quaternion.LookRotation(offset, Vector3.up).eulerAngles;
            var current = Rotation(__instance);
            var blend = BlendFor(feature.Smoothing.Value);

            current.x = Mathf.Clamp(current.x + Mathf.DeltaAngle(current.x, desired.x) * blend, -90f, 90f);
            current.y += Mathf.DeltaAngle(current.y, desired.y) * blend;
            Rotation(__instance) = current;
        }

        private static bool HoldsWeapon(global::Player local)
        {
            return (bool)local.Holding && (bool)local.Holding.HeldItem && (bool)local.Holding.HeldItem.Weapon;
        }

        private static float BlendFor(float smoothing)
        {
            var timeConstant = smoothing * SlowestTimeConstant;
            if (timeConstant <= 0f)
            {
                return 1f;
            }

            return 1f - Mathf.Exp(-Time.deltaTime / timeConstant);
        }
    }
}
