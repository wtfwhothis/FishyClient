using FishyClient.Core;
using HarmonyLib;
using Steamworks;

namespace FishyClient.Features.Online.ChatGuard
{
    [HarmonyPatch(typeof(ChatManager), "ChatMessage", new[] { typeof(CSteamID), typeof(string) })]
    internal static class IncomingChatPatch
    {
        [HarmonyPriority(Priority.First)]
        private static void Prefix(ref string message)
        {
            var feature = FeatureRegistry.Resolve<ChatGuardFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            message = feature.Sanitise(message);
        }
    }
}
