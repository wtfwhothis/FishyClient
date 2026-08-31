using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Options;
using FishyClient.Ui.Theme;
using UnityEngine;

namespace FishyClient.Features.Visuals.Radar
{
    public sealed class RadarFeature : Feature
    {
        private const float SweepInterval = 1f;
        private const float DotSize = 7f;
        private const float LabelWidth = 220f;
        private const float LabelHeight = 16f;
        private const float FarAlpha = 0.25f;

        private readonly List<CreatureMarker> _creatures = new List<CreatureMarker>();
        private float _nextSweep;

        public RadarFeature()
        {
            ShowFish = Register(new BoolOption("showFish", true));
            ShowPlayers = Register(new BoolOption("showPlayers", true));
            MaxDistance = Register(new FloatOption("maxDistance", 120f, 10f, 500f));
            MaxDistance.Suffix = "m";
            ShowDistance = Register(new BoolOption("showDistance", true));
            ShowWorth = Register(new BoolOption("showWorth"));
        }

        public override string Id => "radar";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public BoolOption ShowFish { get; }

        public BoolOption ShowPlayers { get; }

        public FloatOption MaxDistance { get; }

        public BoolOption ShowDistance { get; }

        public BoolOption ShowWorth { get; }

        public override void Tick()
        {
            if (!IsActive || !ShowFish.Value || GameState.LocalPlayer == null)
            {
                _creatures.Clear();
                _nextSweep = 0f;
                return;
            }

            if (Time.unscaledTime < _nextSweep)
            {
                return;
            }

            _nextSweep = Time.unscaledTime + SweepInterval;
            SweepCreatures();
        }

        public override void DrawOverlay()
        {
            if (!GameState.TryGetLocalPlayer(out var localPlayer))
            {
                return;
            }

            var activeCamera = GameState.ActiveCamera;
            if (!(bool)activeCamera || !(bool)localPlayer.Transform)
            {
                return;
            }

            Skin.Ensure(UiSettings.Scale);

            var origin = localPlayer.Transform.position;
            if (ShowFish.Value)
            {
                DrawCreatures(activeCamera, origin);
            }

            if (ShowPlayers.Value)
            {
                DrawPlayers(activeCamera, origin, localPlayer);
            }
        }

        private void SweepCreatures()
        {
            _creatures.Clear();

            var found = Object.FindObjectsByType<global::Creature>(FindObjectsInactive.Exclude);
            for (var index = 0; index < found.Length; index++)
            {
                var creature = found[index];
                if (!(bool)creature)
                {
                    continue;
                }

                _creatures.Add(new CreatureMarker(creature, creature.GetName(), creature.TotalWorth));
            }
        }

        private void DrawCreatures(UnityEngine.Camera activeCamera, Vector3 origin)
        {
            var maxDistance = MaxDistance.Value;
            for (var index = 0; index < _creatures.Count; index++)
            {
                var marker = _creatures[index];
                if (!(bool)marker.Creature)
                {
                    continue;
                }

                var position = marker.Creature.transform.position;
                var distance = Vector3.Distance(origin, position);
                if (distance > maxDistance)
                {
                    continue;
                }

                if (!TryProject(activeCamera, position, out var screenPoint))
                {
                    continue;
                }

                var label = BuildLabel(marker.Name, distance);
                if (ShowWorth.Value)
                {
                    label += " (" + marker.Worth + ")";
                }

                DrawMarker(screenPoint, label, Palette.Accent, distance / maxDistance);
            }
        }

        private void DrawPlayers(UnityEngine.Camera activeCamera, Vector3 origin, global::Player localPlayer)
        {
            var players = GameState.Players;
            if (players == null)
            {
                return;
            }

            var maxDistance = MaxDistance.Value;
            for (var index = 0; index < players.Count; index++)
            {
                var player = players[index];
                if (!(bool)player || player == localPlayer || !(bool)player.Transform)
                {
                    continue;
                }

                var position = player.Transform.position;
                var distance = Vector3.Distance(origin, position);
                if (distance > maxDistance)
                {
                    continue;
                }

                if (!TryProject(activeCamera, position, out var screenPoint))
                {
                    continue;
                }

                DrawMarker(screenPoint, BuildLabel(player.SteamName, distance), Palette.Success, distance / maxDistance);
            }
        }

        private string BuildLabel(string name, float distance)
        {
            var label = string.IsNullOrEmpty(name) ? string.Empty : name;
            if (ShowDistance.Value)
            {
                label += " [" + Mathf.RoundToInt(distance) + "m]";
            }

            return label;
        }

        private static bool TryProject(UnityEngine.Camera activeCamera, Vector3 worldPosition, out Vector2 screenPoint)
        {
            var projected = activeCamera.WorldToScreenPoint(worldPosition);
            if (projected.z <= 0f)
            {
                screenPoint = Vector2.zero;
                return false;
            }

            screenPoint = new Vector2(projected.x, Screen.height - projected.y);
            return true;
        }

        private static void DrawMarker(Vector2 screenPoint, string label, Color color, float distanceFraction)
        {
            var faded = Palette.Fade(color, Mathf.Lerp(1f, FarAlpha, Mathf.Clamp01(distanceFraction)));
            var scale = UiSettings.Scale;
            var dot = DotSize * scale;
            var width = LabelWidth * scale;
            var height = LabelHeight * scale;

            Draw.Fill(
                new Rect(screenPoint.x - dot * 0.5f, screenPoint.y - dot * 0.5f, dot, dot),
                faded,
                dot * 0.5f);

            Draw.Label(
                new Rect(screenPoint.x - width * 0.5f, screenPoint.y - dot - height, width, height),
                label,
                Skin.Centered,
                faded);
        }

        private readonly struct CreatureMarker
        {
            public CreatureMarker(global::Creature creature, string name, int worth)
            {
                Creature = creature;
                Name = name;
                Worth = worth;
            }

            public global::Creature Creature { get; }

            public string Name { get; }

            public int Worth { get; }
        }
    }
}
