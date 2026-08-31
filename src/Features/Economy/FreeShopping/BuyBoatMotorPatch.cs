using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Economy.FreeShopping
{
    [HarmonyPatch(typeof(Server), "BuyBoatMotor")]
    internal static class BuyBoatMotorPatch
    {
        private static void Prefix(ref int cost)
        {
            var feature = FeatureRegistry.Resolve<FreeShoppingFeature>();
            if (feature == null || !feature.IsActive || !feature.FreeBoatUpgrades.Value)
            {
                return;
            }

            cost = 0;
        }
    }
}
