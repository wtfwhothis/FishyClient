using HarmonyLib;

namespace FishyClient.Features.Player.MeleeSpeed
{
    [HarmonyPatch(typeof(Melee), "CanAttack")]
    internal static class CanAttackPatch
    {
        private static void Postfix(Melee __instance, ref bool __result)
        {
            if (__result)
            {
                return;
            }

            var feature = LocalMelee.ResolveFor(__instance);
            if (feature == null || !feature.IgnoreSwingGate.Value)
            {
                return;
            }

            __result = true;
        }
    }
}
