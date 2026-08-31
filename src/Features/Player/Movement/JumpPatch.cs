using HarmonyLib;

namespace FishyClient.Features.Player.Movement
{
    [HarmonyPatch(typeof(PlayerMovement), "Jump")]
    internal static class JumpPatch
    {
        private static readonly AccessTools.FieldRef<PlayerMovement, float> JumpForce =
            AccessTools.FieldRefAccess<PlayerMovement, float>("_jumpForce");

        private static void Prefix(PlayerMovement __instance, out float __state)
        {
            __state = JumpForce(__instance);

            var feature = LocalMovement.ResolveFor(__instance);
            if (feature == null)
            {
                return;
            }

            JumpForce(__instance) = __state * feature.JumpMultiplier.Value;
        }

        private static void Postfix(PlayerMovement __instance, float __state)
        {
            JumpForce(__instance) = __state;
        }
    }
}
