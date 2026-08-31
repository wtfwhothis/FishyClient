using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Economy.Money
{
    [HarmonyPatch(typeof(MoneyManager), "CanAfford")]
    internal static class CanAffordPatch
    {
        private static void Postfix(ref bool __result)
        {
            var feature = FeatureRegistry.Resolve<MoneyFeature>();
            if (feature == null || !feature.IsActive || !feature.AlwaysAfford.Value)
            {
                return;
            }

            __result = true;
        }
    }
}
