using FishyClient.Core;
using HarmonyLib;
using UnityEngine.InputSystem;

namespace FishyClient.Features.Player.Movement
{
    [HarmonyPatch(typeof(PlayerMovement), "JumpInput", new[] { typeof(InputAction.CallbackContext) })]
    internal static class JumpInputPatch
    {
        private static bool Prefix(PlayerMovement __instance)
        {
            var feature = LocalMovement.ResolveFor(__instance);
            if (feature == null || !feature.InfiniteJump.Value)
            {
                return true;
            }

            var localPlayer = GameState.LocalPlayer;
            if (localPlayer == null || localPlayer.BlockInputs)
            {
                return true;
            }

            __instance.Jump();
            return false;
        }
    }
}
