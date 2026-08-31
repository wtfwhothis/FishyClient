using HarmonyLib;

namespace FishyClient.Features.Player.DamageOverride
{
    [HarmonyPatch(typeof(Attachments), "Damage", MethodType.Getter)]
    internal static class WeaponDamagePatch
    {
        private static void Postfix(Attachments __instance, ref int __result)
        {
            var feature = LocalDamage.ResolveFor(__instance);
            if (feature == null)
            {
                return;
            }

            __result = feature.Amplify(__result);
        }
    }
}
