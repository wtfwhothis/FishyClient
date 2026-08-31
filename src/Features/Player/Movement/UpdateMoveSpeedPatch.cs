using HarmonyLib;

namespace FishyClient.Features.Player.Movement
{
    [HarmonyPatch(typeof(PlayerMovement), "UpdateMoveSpeed")]
    internal static class UpdateMoveSpeedPatch
    {
        private static readonly AccessTools.FieldRef<PlayerMovement, float> CurMoveSpeed =
            AccessTools.FieldRefAccess<PlayerMovement, float>("_curMoveSpeed");

        private static void Prefix(PlayerMovement __instance, out float __state)
        {
            __state = 1f;

            var feature = LocalMovement.ResolveFor(__instance);
            if (feature == null || !feature.OverrideSpeed.Value)
            {
                return;
            }

            __state = feature.SpeedMultiplier.Value;
            CurMoveSpeed(__instance) /= __state;
        }

        private static void Postfix(PlayerMovement __instance, float __state)
        {
            CurMoveSpeed(__instance) *= __state;
        }
    }
}
