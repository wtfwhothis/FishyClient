using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Online.ChatColour
{
    [HarmonyPatch(typeof(Server), "SendChatMessage")]
    internal static class SendChatMessagePatch
    {
        private static void Prefix(ref string message)
        {
            var feature = FeatureRegistry.Resolve<ChatColourFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            message = feature.Format(message);
        }
    }
}
