using HarmonyLib;

namespace FishyClient.Features.Player.MeleeSpeed
{
    [HarmonyPatch(typeof(Melee), "FindAttackTarget")]
    internal static class MeleeReachPatch
    {
        private static readonly AccessTools.FieldRef<Melee, float> Range =
            AccessTools.FieldRefAccess<Melee, float>("_range");

        private static void Prefix(Melee __instance, out float __state)
        {
            __state = Range(__instance);

            var feature = LocalMelee.ResolveFor(__instance);
            if (feature == null)
            {
                return;
            }

            Range(__instance) = __state * feature.Reach.Value;
        }

        private static void Postfix(Melee __instance, float __state)
        {
            Range(__instance) = __state;
        }
    }
}
