using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Player.ChatCommands
{
    [HarmonyPatch(typeof(DazedCommands), "IsServerCommand")]
    internal static class IsServerCommandPatch
    {
        private static bool Prefix(string fullCommand, ref bool __result)
        {
            var feature = FeatureRegistry.Resolve<ChatCommandsFeature>();
            if (feature == null || !feature.IsActive)
            {
                return true;
            }

            if (!feature.TryHandle(fullCommand))
            {
                return true;
            }

            __result = true;
            return false;
        }
    }
}
