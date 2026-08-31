using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Fun.CheatConsole
{
    [HarmonyPatch(typeof(SteamManager), "IsDev", MethodType.Getter)]
    internal static class IsDevPatch
    {
        private static void Postfix(ref bool __result)
        {
            var feature = FeatureRegistry.Resolve<CheatConsoleFeature>();
            if (feature == null || !feature.IsActive || !feature.ForceDevAccess.Value)
            {
                return;
            }

            __result = true;
        }
    }
}
