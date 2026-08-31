using FishyClient.Core;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.BossControl
{
    [HarmonyPatch(typeof(BossManager), "GetBossMaxHp", new[] { typeof(int), typeof(float) })]
    internal static class GetBossMaxHpPatch
    {
        private static void Postfix(ref int __result)
        {
            var feature = FeatureRegistry.Resolve<BossControlFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            __result = Mathf.Max(1, Mathf.RoundToInt(__result * feature.HealthMultiplier.Value));
        }
    }
}
