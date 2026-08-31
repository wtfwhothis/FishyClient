using HarmonyLib;

namespace FishyClient.Features.Player.RecoilControl
{
    [HarmonyPatch(typeof(Weapon), "Shoot")]
    internal static class SpreadPatch
    {
        private static readonly AccessTools.FieldRef<Weapon, float> Spread =
            AccessTools.FieldRefAccess<Weapon, float>("_spread");

        private static void Prefix(Weapon __instance, out float __state)
        {
            __state = Spread(__instance);

            var feature = LocalRecoil.ResolveFor(__instance);
            if (feature == null)
            {
                return;
            }

            Spread(__instance) = __state * feature.SpreadMultiplier.Value;
        }

        private static void Postfix(Weapon __instance, float __state)
        {
            Spread(__instance) = __state;
        }
    }
}
