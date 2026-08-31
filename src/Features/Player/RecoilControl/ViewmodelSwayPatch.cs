using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Player.RecoilControl
{
    [HarmonyPatch(typeof(PlayerToolMovement), "Recoil")]
    internal static class ViewmodelSwayPatch
    {
        private static void Prefix(PlayerToolMovement __instance, ref Vector2 recoil)
        {
            var feature = LocalRecoil.ResolveForToolMovement(__instance);
            if (feature == null)
            {
                return;
            }

            recoil *= feature.ViewmodelSway.Value;
        }
    }
}
