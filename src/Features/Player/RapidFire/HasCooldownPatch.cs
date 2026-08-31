using HarmonyLib;

namespace FishyClient.Features.Player.RapidFire
{
    [HarmonyPatch(typeof(Weapon), "HasCooldown")]
    internal static class HasCooldownPatch
    {
        private static void Postfix(Weapon __instance, ref bool __result)
        {
            if (!__result)
            {
                return;
            }

            var feature = LocalWeapon.ResolveFor(__instance);
            if (feature == null || !feature.IgnoreCooldown.Value)
            {
                return;
            }

            __result = false;
        }
    }
}
