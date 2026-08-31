using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Fishing.FishWeight
{
    [HarmonyPatch(typeof(CreatureUtils), "GetWeightWithStandardDeviation")]
    internal static class CreatureWeightRollPatch
    {
        private static void Postfix(ref float __result)
        {
            var feature = FeatureRegistry.Resolve<FishWeightFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            __result = feature.ScaleRoll(__result);
        }
    }
}
