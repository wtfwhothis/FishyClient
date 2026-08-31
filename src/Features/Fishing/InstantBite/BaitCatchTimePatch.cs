using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Fishing.InstantBite
{
    [HarmonyPatch(typeof(Bait), "UnderwaterCheck")]
    internal static class BaitCatchTimePatch
    {
        private static readonly AccessTools.FieldRef<Bait, float> RandomizedCatchTimeRef =
            AccessTools.FieldRefAccess<Bait, float>("<RandomizedCatchTime>k__BackingField");

        private static void Postfix(Bait __instance)
        {
            var feature = FeatureRegistry.Resolve<InstantBiteFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            RandomizedCatchTimeRef(__instance) = feature.BiteDelay.Value;
        }
    }
}
