using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using Steamworks;

namespace FishyClient.Features.Online.DirectJoin
{
    public sealed class DirectJoinFeature : Feature
    {
        public DirectJoinFeature()
            : base(true)
        {
            SteamId = Register(new TextOption("steamId"));
            SteamId.Placeholder = "76561198000000000";

            JoinTarget = Register(new CommandOption("joinTarget", Execute));
            JoinTarget.EnabledWhen = () => IsActive && ulong.TryParse(SteamId.Value.Trim(), out var parsed) && parsed > 0;
        }

        public override string Id => "directJoin";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override bool IsToggleable => false;

        public TextOption SteamId { get; }

        public CommandOption JoinTarget { get; }

        private void Execute()
        {
            if (!ulong.TryParse(SteamId.Value.Trim(), out var rawId) || rawId == 0)
            {
                Notifier.Push(Strings.Get("notify.invalidSteamId"), NotificationKind.Warning);
                return;
            }

            var target = new CSteamID(rawId);
            if (!SteamFriends.GetFriendGamePlayed(target, out var info)
                || info.m_gameID.AppID() != SteamUtils.GetAppID()
                || info.m_steamIDLobby == CSteamID.Nil)
            {
                Notifier.Push(Strings.Get("notify.joinTargetNotFound"), NotificationKind.Warning);
                return;
            }

            if (SteamManager.CurrentLobbyID != CSteamID.Nil)
            {
                SteamManager.LeaveLobby(DisconnectReason.None);
            }

            SteamMatchmaking.JoinLobby(info.m_steamIDLobby);

            var name = SteamFriends.GetFriendPersonaName(target);
            Notifier.Push(
                Strings.Format("notify.joinAttempted", string.IsNullOrEmpty(name) ? rawId.ToString() : name),
                NotificationKind.Success);
        }
    }
}
