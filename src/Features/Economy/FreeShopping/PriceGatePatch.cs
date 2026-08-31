using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Economy.FreeShopping
{
    [HarmonyPatch(typeof(MoneyManager), "CanAfford")]
    internal static class PriceGatePatch
    {
        private static void Postfix(ref bool __result)
        {
            if (__result || GameState.IsHost)
            {
                return;
            }

            var feature = FeatureRegistry.Resolve<FreeShoppingFeature>();
            if (feature == null || !feature.BypassesPriceGate)
            {
                return;
            }

            __result = true;
        }
    }
}
