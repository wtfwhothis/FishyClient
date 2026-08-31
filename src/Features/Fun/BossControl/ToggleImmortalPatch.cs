using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Fun.BossControl
{
    [HarmonyPatch(typeof(BossManager), "ToggleImmortal")]
    internal static class ToggleImmortalPatch
    {
        private static void Prefix(ref bool to)
        {
            var feature = FeatureRegistry.Resolve<BossControlFeature>();
            if (feature == null || !feature.IsActive || !feature.ImmortalBoss.Value)
            {
                return;
            }

            to = true;
        }
    }
}
