using HarmonyLib;

namespace FishyClient.Features.Player.RecoilControl
{
    [HarmonyPatch(typeof(Weapon), "Shoot")]
    internal static class PelletCountPatch
    {
        private static readonly AccessTools.FieldRef<Weapon, int> ProjectileCountPerShot =
            AccessTools.FieldRefAccess<Weapon, int>("_projectileCountPerShot");

        private static void Prefix(Weapon __instance, out int __state)
        {
            __state = ProjectileCountPerShot(__instance);

            var feature = LocalRecoil.ResolveFor(__instance);
            if (feature == null)
            {
                return;
            }

            ProjectileCountPerShot(__instance) = feature.PelletCount.Value;
        }

        private static void Postfix(Weapon __instance, int __state)
        {
            ProjectileCountPerShot(__instance) = __state;
        }
    }
}
