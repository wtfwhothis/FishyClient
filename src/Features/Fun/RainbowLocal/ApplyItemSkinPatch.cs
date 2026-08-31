using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.RainbowLocal
{
    [HarmonyPatch(typeof(ShaderManager), "ApplyItemSkin", new[] { typeof(ItemSkin), typeof(Renderer), typeof(bool) })]
    internal static class ApplyItemSkinPatch
    {
        private static void Postfix(Renderer rend, bool forBoat)
        {
            if (forBoat || !(bool)rend)
            {
                return;
            }

            var feature = FeatureRegistry.Resolve<RainbowLocalFeature>();
            if (feature == null || !feature.IsActive || !feature.IncludeItems.Value)
            {
                return;
            }

            RainbowItems.Paint(rend);
        }
    }
}
