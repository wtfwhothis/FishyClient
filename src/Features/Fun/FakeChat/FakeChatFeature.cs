using System;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using HarmonyLib;

namespace FishyClient.Features.Fun.FakeChat
{
    public sealed class FakeChatFeature : Feature
    {
        private static readonly AccessTools.FieldRef<ChatManager> ChatInstance =
            AccessTools.StaticFieldRefAccess<ChatManager>(AccessTools.Field(typeof(ChatManager), "_instance"));

        public FakeChatFeature()
            : base(true)
        {
            Name = Register(new TextOption("name"));
            Name.Placeholder = "Dave";

            NameColour = Register(new TextOption("nameColour"));
            NameColour.Placeholder = "4CE8B0";

            Message = Register(new TextOption("message"));

            Send = Register(new CommandOption("send", ExecuteSend));
            Send.EnabledWhen = HasPayload;
        }

        public override string Id => "fakeChat";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override bool IsToggleable => false;

        public TextOption Name { get; }

        public TextOption NameColour { get; }

        public TextOption Message { get; }

        public CommandOption Send { get; }

        private bool HasPayload()
        {
            return !string.IsNullOrWhiteSpace(Name.Value) && !string.IsNullOrWhiteSpace(Message.Value);
        }

        private void ExecuteSend()
        {
            if (!(bool)ChatInstance())
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return;
            }

            ChatManager.ChatMessage(Compose());
            Notifier.Push(Strings.Get("notify.chatPreviewed"), NotificationKind.Info);
        }

        private string Compose()
        {
            var label = Name.Value.Trim();
            var hex = ResolveHex(NameColour.Value);
            if (hex != null)
            {
                label = "<color=#" + hex + ">" + label + "</color>";
            }

            return "[" + label + "] " + Message.Value;
        }

        private static string ResolveHex(string value)
        {
            var candidate = value.Trim();
            if (candidate.Length > 0 && candidate[0] == '#')
            {
                candidate = candidate.Substring(1);
            }

            if (candidate.Length != 6 && candidate.Length != 8)
            {
                return null;
            }

            for (var index = 0; index < candidate.Length; index++)
            {
                if (!Uri.IsHexDigit(candidate[index]))
                {
                    return null;
                }
            }

            return candidate;
        }
    }
}
