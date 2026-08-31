using System.Collections.Generic;
using UnityEngine;

namespace FishyClient.Core
{
    public static class GameState
    {
        public static Player LocalPlayer => (bool)Player.LocalPlayer ? Player.LocalPlayer : null;

        public static bool IsInGame => (bool)Server.Instance;

        public static bool IsHost => (bool)Server.Instance && Server.Instance.IsServerInitialized;

        public static bool IsTyping => ChatManager.IsTyping;

        public static bool IsPaused => PauseManager.IsPaused;

        public static Camera ActiveCamera => GameInfo.CurCamera;

        public static IReadOnlyList<Player> Players => PlayerManager.Players;

        public static bool TryGetLocalPlayer(out Player player)
        {
            player = LocalPlayer;
            return player != null;
        }
    }
}
