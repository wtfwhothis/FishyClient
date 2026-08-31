using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Player.SilentAim
{
    [HarmonyPatch(typeof(ProjectileManager), nameof(ProjectileManager.AddProjectile))]
    internal static class SingleProjectilePatch
    {
        private static void Prefix(global::Player owner, bool isLocal, Vector3 pos, ref Vector3 velocity, bool fromNpc)
        {
            if (!SilentShot.TryResolveAimPoint(owner, isLocal, fromNpc, out var aimPoint))
            {
                return;
            }

            velocity = SilentShot.Redirect(pos, aimPoint, velocity);
        }
    }
}
