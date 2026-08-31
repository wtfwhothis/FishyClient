using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fishing.InstantBite
{
    [HarmonyPatch(typeof(Bait), "IncreaseUnderwaterTime")]
    internal static class BaitReelRequirementPatch
    {
        private static readonly AccessTools.FieldRef<Bait, float> TimeUnderWaterRef =
            AccessTools.FieldRefAccess<Bait, float>("<TimeUnderWater>k__BackingField");

        private static bool Prefix(Bait __instance)
        {
            var feature = FeatureRegistry.Resolve<InstantBiteFeature>();
            if (feature == null || !feature.IsActive || !feature.IgnoreReelRequirement.Value)
            {
                return true;
            }

            TimeUnderWaterRef(__instance) += Time.fixedDeltaTime;
            return false;
        }
    }
}
