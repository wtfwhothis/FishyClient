using System;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using Steamworks;
using UnityEngine;

namespace FishyClient.Features.Online.LobbyBrowser
{
    public sealed class LobbyBrowserFeature : Feature
    {
        private const int MaxSearchResults = 50;
        private const float SearchTimeout = 15f;
        private const string LobbyNameKey = "name";
        private const string LobbyVersionKey = "version";

        private readonly LobbyDirectory _directory = new LobbyDirectory();

        private CallResult<LobbyMatchList_t> _searchResult;
        private bool _searchPending;
        private float _searchStartedAt;

        public LobbyBrowserFeature()
            : base(true)
        {
            Found = Register(new DynamicChoiceOption("found", () => _directory.Labels));

            Refresh = Register(new CommandOption("refresh", ExecuteRefresh));
            Refresh.EnabledWhen = () => IsActive && !IsSearchPending;

            ScanRecent = Register(new CommandOption("scanRecent", ExecuteScanRecent));
            ScanRecent.EnabledWhen = () => IsActive;

            Join = Register(new CommandOption("join", ExecuteJoin));
            Join.EnabledWhen = () => IsActive && _directory.Count > 0;

            PublishMyLobby = Register(new CommandOption("publishMyLobby", ExecutePublishMyLobby));
            PublishMyLobby.EnabledWhen = () => IsActive && SteamManager.CurrentLobbyID != CSteamID.Nil;
        }

        public override string Id => "lobbyBrowser";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Found { get; }

        public CommandOption Refresh { get; }

        public CommandOption ScanRecent { get; }

        public CommandOption Join { get; }

        public CommandOption PublishMyLobby { get; }

        private bool IsSearchPending => _searchPending && Time.unscaledTime - _searchStartedAt < SearchTimeout;

        private static bool IsSteamReady
        {
            get
            {
                try
                {
                    return SteamAPI.IsSteamRunning();
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        private void ExecuteRefresh()
        {
            if (!IsSteamReady)
            {
                Notifier.Push(Strings.Get("notify.steamUnavailable"), NotificationKind.Warning);
                return;
            }

            if (IsSearchPending)
            {
                Notifier.Push(Strings.Get("notify.lobbySearchBusy"), NotificationKind.Info);
                return;
            }

            if (_searchResult == null)
            {
                _searchResult = CallResult<LobbyMatchList_t>.Create(HandleSearchResult);
            }

            SteamMatchmaking.AddRequestLobbyListStringFilter(
                LobbyVersionKey,
                Application.version,
                ELobbyComparison.k_ELobbyComparisonEqual);
            SteamMatchmaking.AddRequestLobbyListResultCountFilter(MaxSearchResults);

            _searchResult.Set(SteamMatchmaking.RequestLobbyList());
            _searchPending = true;
            _searchStartedAt = Time.unscaledTime;

            Notifier.Push(Strings.Get("notify.lobbySearchStarted"), NotificationKind.Info);
        }

        private void HandleSearchResult(LobbyMatchList_t result, bool failed)
        {
            _searchPending = false;

            if (failed)
            {
                Notifier.Push(Strings.Get("notify.lobbySearchFailed"), NotificationKind.Warning);
                return;
            }

            _directory.Clear();

            var matches = (int)result.m_nLobbiesMatching;
            for (var index = 0; index < matches; index++)
            {
                var lobby = SteamMatchmaking.GetLobbyByIndex(index);
                if (!IsListable(lobby))
                {
                    continue;
                }

                _directory.Add(
                    lobby,
                    SteamMatchmaking.GetLobbyData(lobby, LobbyNameKey),
                    SteamMatchmaking.GetNumLobbyMembers(lobby));
            }

            ReportDiscovery(_directory.Count);
        }

        private void ExecuteScanRecent()
        {
            if (!IsSteamReady)
            {
                Notifier.Push(Strings.Get("notify.steamUnavailable"), NotificationKind.Warning);
                return;
            }

            ReportDiscovery(ScanCoplayFriends() + ScanSteamFriends());
        }

        private int ScanCoplayFriends()
        {
            var discovered = 0;
            var total = SteamFriends.GetCoplayFriendCount();

            for (var index = 0; index < total; index++)
            {
                if (TryAddLobbyOf(SteamFriends.GetCoplayFriend(index)))
                {
                    discovered++;
                }
            }

            return discovered;
        }

        private int ScanSteamFriends()
        {
            var discovered = 0;
            var total = SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagImmediate);

            for (var index = 0; index < total; index++)
            {
                if (TryAddLobbyOf(SteamFriends.GetFriendByIndex(index, EFriendFlags.k_EFriendFlagImmediate)))
                {
                    discovered++;
                }
            }

            return discovered;
        }

        private bool TryAddLobbyOf(CSteamID user)
        {
            if (user == CSteamID.Nil)
            {
                return false;
            }

            if (!SteamFriends.GetFriendGamePlayed(user, out var played)
                || played.m_gameID.AppID() != SteamUtils.GetAppID()
                || !IsListable(played.m_steamIDLobby))
            {
                return false;
            }

            var lobby = played.m_steamIDLobby;
            var name = SteamMatchmaking.GetLobbyData(lobby, LobbyNameKey);
            if (string.IsNullOrEmpty(name))
            {
                name = SteamFriends.GetFriendPersonaName(user);
            }

            return _directory.Add(lobby, name, SteamMatchmaking.GetNumLobbyMembers(lobby));
        }

        private void ExecuteJoin()
        {
            if (!IsSteamReady)
            {
                Notifier.Push(Strings.Get("notify.steamUnavailable"), NotificationKind.Warning);
                return;
            }

            if (!_directory.TryGet(Found.Index, out var entry))
            {
                Notifier.Push(Strings.Get("notify.selectLobbyFirst"), NotificationKind.Warning);
                return;
            }

            if (SteamManager.CurrentLobbyID != CSteamID.Nil)
            {
                SteamManager.LeaveLobby(DisconnectReason.None);
            }

            SteamMatchmaking.JoinLobby(entry.Id);
            Notifier.Push(Strings.Get("notify.joiningLobby"), NotificationKind.Success);
        }

        private void ExecutePublishMyLobby()
        {
            if (!IsSteamReady)
            {
                Notifier.Push(Strings.Get("notify.steamUnavailable"), NotificationKind.Warning);
                return;
            }

            var lobby = SteamManager.CurrentLobbyID;
            if (lobby == CSteamID.Nil)
            {
                Notifier.Push(Strings.Get("notify.noActiveLobby"), NotificationKind.Warning);
                return;
            }

            if (SteamMatchmaking.GetLobbyOwner(lobby) != SteamUser.GetSteamID())
            {
                Notifier.Push(Strings.Get("notify.lobbyNotOwner"), NotificationKind.Warning);
                return;
            }

            if (!SteamMatchmaking.SetLobbyType(lobby, ELobbyType.k_ELobbyTypePublic)
                || !SteamMatchmaking.SetLobbyJoinable(lobby, true))
            {
                Notifier.Push(Strings.Get("notify.lobbyPublishFailed"), NotificationKind.Warning);
                return;
            }

            Notifier.Push(Strings.Get("notify.lobbyPublished"), NotificationKind.Success);
        }

        private void ReportDiscovery(int discovered)
        {
            if (discovered <= 0)
            {
                Notifier.Push(Strings.Get("notify.noLobbiesFound"), NotificationKind.Warning);
                return;
            }

            Notifier.Push(Strings.Format("notify.lobbiesFound", discovered), NotificationKind.Success);
        }

        private static bool IsListable(CSteamID lobby)
        {
            return lobby != CSteamID.Nil && lobby != SteamManager.CurrentLobbyID;
        }
    }
}
