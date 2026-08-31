using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.BirdControl
{
    [HarmonyPatch(
        typeof(CreatureUtils),
        "GetFlyDirection",
        new[] { typeof(Transform), typeof(float), typeof(float), typeof(float), typeof(bool) })]
    internal static class FlockHomePatch
    {
        private static void Prefix(out global::Player __state)
        {
            __state = global::Player.LocalPlayer;

            var feature = FeatureRegistry.Resolve<BirdControlFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            var anchor = feature.FlockAnchor;
            if (!(bool)anchor || !(bool)anchor.Transform)
            {
                return;
            }

            global::Player.LocalPlayer = anchor;
        }

        private static void Postfix(global::Player __state)
        {
            global::Player.LocalPlayer = __state;
        }
    }
}
