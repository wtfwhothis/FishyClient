using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Economy.FreeShopping
{
    [HarmonyPatch(typeof(Server), "BuyBait")]
    internal static class BuyBaitPatch
    {
        private static void Prefix(ref int cost)
        {
            var feature = FeatureRegistry.Resolve<FreeShoppingFeature>();
            if (feature == null || !feature.IsActive || !feature.FreeBaits.Value)
            {
                return;
            }

            cost = 0;
        }
    }
}
