using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Fishing.LootControl
{
    [HarmonyPatch(typeof(CreatureManager), "HookItem")]
    internal static class HookItemShinyPatch
    {
        private static readonly AccessTools.FieldRef<CreatureManager, int> ShinyChanceRef =
            AccessTools.FieldRefAccess<CreatureManager, int>("_shinyCreatureChance");

        private static void Prefix(CreatureManager __instance, out int? __state)
        {
            var feature = FeatureRegistry.Resolve<LootControlFeature>();
            if (feature == null || !feature.IsActive)
            {
                __state = null;
                return;
            }

            __state = ShinyChanceRef(__instance);
            ShinyChanceRef(__instance) = feature.RolledChancePercent;
        }

        private static void Postfix(CreatureManager __instance, int? __state)
        {
            if (!__state.HasValue)
            {
                return;
            }

            ShinyChanceRef(__instance) = __state.Value;
        }
    }
}
