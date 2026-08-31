using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Online.SpawnColours
{
    [HarmonyPatch(typeof(PlayerSkin), "SetServerColors")]
    internal static class SetServerColorsPatch
    {
        private static void Prefix(ref Vector3 skinColor, ref Vector3 outfitColor)
        {
            var feature = FeatureRegistry.Resolve<SpawnColoursFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            feature.Rewrite(ref skinColor, ref outfitColor);
        }
    }
}
