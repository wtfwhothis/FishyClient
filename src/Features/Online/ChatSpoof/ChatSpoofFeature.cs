using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using Steamworks;

namespace FishyClient.Features.Online.ChatSpoof
{
    public sealed class ChatSpoofFeature : Feature
    {
        public ChatSpoofFeature()
            : base(true)
        {
            SenderId = Register(new TextOption("senderId"));
            SenderId.Placeholder = "76561198000000000";

            Message = Register(new TextOption("message"));
            Message.Placeholder = "Hello";

            Send = Register(new CommandOption("send", ExecuteSend));
            PreviewLocally = Register(new CommandOption("previewLocally", ExecutePreview));

            Send.EnabledWhen = HasPayload;
            PreviewLocally.EnabledWhen = HasPayload;
        }

        public override string Id => "chatSpoof";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override FeatureScope Scope => FeatureScope.Host;

        public override bool IsToggleable => false;

        public TextOption SenderId { get; }

        public TextOption Message { get; }

        public CommandOption Send { get; }

        public CommandOption PreviewLocally { get; }

        private bool HasPayload()
        {
            return !string.IsNullOrWhiteSpace(SenderId.Value) && !string.IsNullOrWhiteSpace(Message.Value);
        }

        private void ExecuteSend()
        {
            if (!TryResolveIdentity(out var identity))
            {
                return;
            }

            if (!(bool)OnlineChatManager.Instance)
            {
                Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
                return;
            }

            OnlineChatManager.Instance.SendChatMessage(identity, Message.Value);
            Notifier.Push(Strings.Get("notify.chatSent"), NotificationKind.Success);
        }

        private void ExecutePreview()
        {
            if (!TryResolveIdentity(out var identity))
            {
                return;
            }

            ChatManager.ChatMessage(new CSteamID(identity), Message.Value);
            Notifier.Push(Strings.Get("notify.chatPreviewed"), NotificationKind.Info);
        }

        private bool TryResolveIdentity(out ulong identity)
        {
            identity = 0UL;

            if (!GameState.IsHost)
            {
                Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
                return false;
            }

            if (!ulong.TryParse(SenderId.Value.Trim(), out identity) || identity == 0UL)
            {
                Notifier.Push(Strings.Get("notify.invalidSteamId"), NotificationKind.Warning);
                return false;
            }

            return true;
        }
    }
}
