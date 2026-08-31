using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Player.RecoilControl
{
    [HarmonyPatch(typeof(PlayerCamera), "Recoil")]
    internal static class CameraRecoilPatch
    {
        private static void Prefix(PlayerCamera __instance, ref Vector2 recoil)
        {
            var feature = LocalRecoil.ResolveForCamera(__instance);
            if (feature == null)
            {
                return;
            }

            recoil *= feature.CameraRecoil.Value;
        }
    }
}
