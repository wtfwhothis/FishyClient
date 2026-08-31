using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using Steamworks;
using UnityEngine;

namespace FishyClient.Features.Online.LobbyLink
{
    public sealed class LobbyLinkFeature : Feature
    {
        public LobbyLinkFeature()
            : base(true)
        {
            LobbyId = Register(new TextOption("lobbyId"));
            LobbyId.Placeholder = "109775240xxxxxxxx";

            CopyLobbyId = Register(new CommandOption("copyLobbyId", ExecuteCopy));
            CopyLobbyId.EnabledWhen = () => IsActive && SteamManager.CurrentLobbyID != CSteamID.Nil;

            JoinLobbyId = Register(new CommandOption("joinLobbyId", ExecuteJoin));
            JoinLobbyId.EnabledWhen = () => IsActive && ulong.TryParse(LobbyId.Value.Trim(), out var parsed) && parsed > 0;
        }

        public override string Id => "lobbyLink";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override bool IsToggleable => false;

        public TextOption LobbyId { get; }

        public CommandOption CopyLobbyId { get; }

        public CommandOption JoinLobbyId { get; }

        private void ExecuteCopy()
        {
            var current = SteamManager.CurrentLobbyID;
            if (current == CSteamID.Nil)
            {
                Notifier.Push(Strings.Get("notify.noActiveLobby"), NotificationKind.Warning);
                return;
            }

            GUIUtility.systemCopyBuffer = current.m_SteamID.ToString();
            Notifier.Push(Strings.Get("notify.lobbyIdCopied"), NotificationKind.Success);
        }

        private void ExecuteJoin()
        {
            if (!ulong.TryParse(LobbyId.Value.Trim(), out var rawId) || rawId == 0)
            {
                Notifier.Push(Strings.Get("notify.invalidLobbyId"), NotificationKind.Warning);
                return;
            }

            var target = new CSteamID(rawId);
            if (SteamManager.CurrentLobbyID != CSteamID.Nil)
            {
                SteamManager.LeaveLobby(DisconnectReason.None);
            }

            SteamMatchmaking.JoinLobby(target);
            Notifier.Push(Strings.Get("notify.joiningLobby"), NotificationKind.Success);
        }
    }
}
