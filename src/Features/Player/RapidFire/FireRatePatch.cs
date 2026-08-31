using HarmonyLib;

namespace FishyClient.Features.Player.RapidFire
{
    [HarmonyPatch(typeof(Weapon), "Shoot")]
    internal static class FireRatePatch
    {
        private static readonly AccessTools.FieldRef<Weapon, float> TimeBetweenShots =
            AccessTools.FieldRefAccess<Weapon, float>("_timeBetweenShots");

        private static void Prefix(Weapon __instance, out float __state)
        {
            __state = TimeBetweenShots(__instance);

            var feature = LocalWeapon.ResolveFor(__instance);
            if (feature == null)
            {
                return;
            }

            TimeBetweenShots(__instance) = __state / feature.FireRateMultiplier.Value;
        }

        private static void Postfix(Weapon __instance, float __state)
        {
            TimeBetweenShots(__instance) = __state;
        }
    }
}
