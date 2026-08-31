using HarmonyLib;

namespace FishyClient.Features.Player.Movement
{
    [HarmonyPatch(typeof(PlayerMovement), "UnderWaterCheck")]
    internal static class UnderWaterCheckPatch
    {
        private const float SuppressedDamageDelay = float.MaxValue;

        private static readonly AccessTools.FieldRef<PlayerMovement, float> UnderwaterDamageDelay =
            AccessTools.FieldRefAccess<PlayerMovement, float>("_underwaterDamageDelay");

        private static void Prefix(PlayerMovement __instance, out float __state)
        {
            __state = UnderwaterDamageDelay(__instance);

            var feature = LocalMovement.ResolveFor(__instance);
            if (feature == null || !feature.NoDrown.Value)
            {
                return;
            }

            UnderwaterDamageDelay(__instance) = SuppressedDamageDelay;
        }

        private static void Postfix(PlayerMovement __instance, float __state)
        {
            UnderwaterDamageDelay(__instance) = __state;
        }
    }
}
