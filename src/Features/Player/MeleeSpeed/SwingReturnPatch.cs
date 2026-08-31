using HarmonyLib;

namespace FishyClient.Features.Player.MeleeSpeed
{
    [HarmonyPatch(typeof(Melee), "MoveReturn")]
    internal static class SwingReturnPatch
    {
        private static readonly AccessTools.FieldRef<Melee, float> ReturnSpeed =
            AccessTools.FieldRefAccess<Melee, float>("_returnSpeed");

        private static void Prefix(Melee __instance, out float __state)
        {
            __state = ReturnSpeed(__instance);

            var feature = LocalMelee.ResolveFor(__instance);
            if (feature == null)
            {
                return;
            }

            ReturnSpeed(__instance) = __state * feature.SwingSpeed.Value;
        }

        private static void Postfix(Melee __instance, float __state)
        {
            ReturnSpeed(__instance) = __state;
        }
    }
}
