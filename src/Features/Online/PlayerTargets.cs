using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using UnityEngine;

namespace FishyClient.Features.Online
{
    internal static class PlayerTargets
    {
        public const int EveryoneIndex = 0;

        private static readonly List<string> Labels = new List<string>();
        private static int _builtFrame = -1;

        public static IReadOnlyList<string> CurrentLabels()
        {
            if (_builtFrame == Time.frameCount)
            {
                return Labels;
            }

            _builtFrame = Time.frameCount;
            Labels.Clear();
            Labels.Add(Strings.Get("target.everyone"));

            var players = GameState.Players;
            for (var index = 0; index < players.Count; index++)
            {
                Labels.Add(DisplayName(players[index]));
            }

            return Labels;
        }

        public static void Resolve(int selectedIndex, bool includeSelf, List<global::Player> buffer)
        {
            buffer.Clear();

            var players = GameState.Players;
            var local = GameState.LocalPlayer;

            if (selectedIndex == EveryoneIndex)
            {
                for (var index = 0; index < players.Count; index++)
                {
                    var player = players[index];
                    if (!(bool)player || (!includeSelf && player == local))
                    {
                        continue;
                    }

                    buffer.Add(player);
                }

                return;
            }

            var position = selectedIndex - 1;
            if (position >= 0 && position < players.Count && (bool)players[position])
            {
                buffer.Add(players[position]);
            }
        }

        public static string DisplayName(global::Player player)
        {
            if (!(bool)player || string.IsNullOrEmpty(player.SteamName))
            {
                return Strings.Get("target.unknown");
            }

            return player.SteamName;
        }

        public static bool TryPrepare(out Server server, out global::Player local)
        {
            server = (bool)Server.Instance ? Server.Instance : null;
            local = GameState.LocalPlayer;

            if (server == null || local == null || !(bool)local.Transform)
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return false;
            }

            return true;
        }

        public static float YawOf(global::Player player)
        {
            return (bool)player.Transform ? player.Transform.eulerAngles.y : 0f;
        }
    }
}
