using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Visuals.Nametags
{
    [HarmonyPatch(typeof(OtherPlayer), "SetPlayerName")]
    internal static class SetPlayerNamePatch
    {
        private static void Postfix(OtherPlayer __instance)
        {
            var feature = FeatureRegistry.Resolve<NametagsFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            NametagStyler.RefreshFor(feature, __instance);
        }
    }
}
