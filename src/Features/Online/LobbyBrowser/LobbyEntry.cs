using Steamworks;

namespace FishyClient.Features.Online.LobbyBrowser
{
    internal sealed class LobbyEntry
    {
        public LobbyEntry(CSteamID id, string name, int memberCount)
        {
            Id = id;
            Name = name;
            MemberCount = memberCount;
        }

        public CSteamID Id { get; }

        public string Name { get; }

        public int MemberCount { get; }
    }
}
