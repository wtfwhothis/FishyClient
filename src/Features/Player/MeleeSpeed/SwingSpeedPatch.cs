using HarmonyLib;

namespace FishyClient.Features.Player.MeleeSpeed
{
    [HarmonyPatch(typeof(Melee), "MoveAttack")]
    internal static class SwingSpeedPatch
    {
        private static readonly AccessTools.FieldRef<Melee, float> MoveForwardSpeed =
            AccessTools.FieldRefAccess<Melee, float>("_moveForwardSpeed");

        private static void Prefix(Melee __instance, out float __state)
        {
            __state = MoveForwardSpeed(__instance);

            var feature = LocalMelee.ResolveFor(__instance);
            if (feature == null)
            {
                return;
            }

            MoveForwardSpeed(__instance) = __state * feature.SwingSpeed.Value;
        }

        private static void Postfix(Melee __instance, float __state)
        {
            MoveForwardSpeed(__instance) = __state;
        }
    }
}
