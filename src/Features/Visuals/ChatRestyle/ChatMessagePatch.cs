using FishyClient.Core;
using HarmonyLib;
using Steamworks;

namespace FishyClient.Features.Visuals.ChatRestyle
{
    [HarmonyPatch(typeof(ChatManager), "ChatMessage", new[] { typeof(CSteamID), typeof(string) })]
    internal static class ChatMessagePatch
    {
        private static bool Prefix(CSteamID from, string message)
        {
            var feature = FeatureRegistry.Resolve<ChatRestyleFeature>();
            if (feature == null || !feature.IsActive || from == SteamManager.CurrentLobbyID)
            {
                return true;
            }

            ChatManager.ChatMessage(feature.Compose(from, message));
            return false;
        }
    }
}
