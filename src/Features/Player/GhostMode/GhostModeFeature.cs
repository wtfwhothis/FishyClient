using FishyClient.Core;
using UnityEngine;

namespace FishyClient.Features.Player.GhostMode
{
    public sealed class GhostModeFeature : Feature
    {
        private const float ReassertInterval = 1f;

        private global::Player _flagged;
        private float _nextAssertTime;

        public override string Id => "ghostMode";

        public override FeatureCategory Category => FeatureCategory.Player;

        public override void Tick()
        {
            if (!IsActive || Time.unscaledTime < _nextAssertTime)
            {
                return;
            }

            _nextAssertTime = Time.unscaledTime + ReassertInterval;

            var player = GameState.LocalPlayer;
            if (!(bool)player || (player.IsAfk && _flagged == player))
            {
                return;
            }

            Apply(player, immune: true);
        }

        protected override void OnActivated()
        {
            _nextAssertTime = Time.unscaledTime + ReassertInterval;
            Apply(GameState.LocalPlayer, immune: true);
        }

        protected override void OnDeactivated()
        {
            Apply(_flagged, immune: false);
        }

        private void Apply(global::Player player, bool immune)
        {
            var server = (bool)Server.Instance ? Server.Instance : null;
            if (server == null || !(bool)player)
            {
                return;
            }

            server.SetIsAfk(player, immune, fromPause: false);
            _flagged = immune ? player : null;
        }
    }
}
