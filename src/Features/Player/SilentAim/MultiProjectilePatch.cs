using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Player.SilentAim
{
    [HarmonyPatch(typeof(ProjectileManager), nameof(ProjectileManager.AddProjectiles))]
    internal static class MultiProjectilePatch
    {
        private static void Prefix(global::Player owner, bool isLocal, Vector3 pos, Vector3[] velocities, bool canHitOwner)
        {
            if (velocities == null || velocities.Length == 0)
            {
                return;
            }

            if (!SilentShot.TryResolveAimPoint(owner, isLocal, canHitOwner, out var aimPoint))
            {
                return;
            }

            for (var index = 0; index < velocities.Length; index++)
            {
                velocities[index] = SilentShot.Redirect(pos, aimPoint, velocities[index]);
            }
        }
    }
}
