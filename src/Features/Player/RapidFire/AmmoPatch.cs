using HarmonyLib;

namespace FishyClient.Features.Player.RapidFire
{
    [HarmonyPatch(typeof(Weapon), "Ammo", MethodType.Getter)]
    internal static class AmmoPatch
    {
        private static void Postfix(Weapon __instance, ref int __result)
        {
            var feature = LocalWeapon.ResolveFor(__instance);
            if (feature == null || !feature.InfiniteAmmo.Value)
            {
                return;
            }

            __result = __instance.Attachments.AmmoPerMag;
        }
    }
}
