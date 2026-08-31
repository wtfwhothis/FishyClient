using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Economy.FreeShopping
{
    [HarmonyPatch(typeof(Server), "BuyItem", new[] { typeof(byte), typeof(global::Player), typeof(Item), typeof(Vector3), typeof(Quaternion), typeof(bool) })]
    internal static class BuyItemPatch
    {
        private static void Prefix(ref bool isFree)
        {
            var feature = FeatureRegistry.Resolve<FreeShoppingFeature>();
            if (feature == null || !feature.IsActive || !feature.FreeItems.Value)
            {
                return;
            }

            isFree = true;
        }
    }
}
