using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Options;
using FishyClient.Ui.Theme;
using UnityEngine;

namespace FishyClient.Features.Visuals.Esp
{
    public sealed class EspFeature : Feature
    {
        private const float SweepInterval = 1f;
        private const float NearAlpha = 1f;
        private const float FarAlpha = 0.3f;
        private const int PlayerMaxHealth = 100;

        private readonly List<CreatureMarker> _creatures = new List<CreatureMarker>();
        private readonly Dictionary<global::Player, EspBoundsSource> _playerBounds = new Dictionary<global::Player, EspBoundsSource>();
        private readonly List<string> _lines = new List<string>();
        private float _nextSweep;

        public EspFeature()
        {
            ShowFish = Register(new BoolOption("showFish", true));
            ShowPlayers = Register(new BoolOption("showPlayers", true));

            BoxMode = Register(new ChoiceOption(
                "boxMode",
                1,
                "choice.espBox.off",
                "choice.espBox.full",
                "choice.espBox.corners"));

            Tracers = Register(new ChoiceOption(
                "tracers",
                0,
                "choice.espTracer.off",
                "choice.espTracer.bottom",
                "choice.espTracer.centre"));

            ShowName = Register(new BoolOption("showName", true));
            ShowDistance = Register(new BoolOption("showDistance", true));
            ShowHealth = Register(new BoolOption("showHealth", false));

            MaxDistance = Register(new FloatOption("maxDistance", 150f, 10f, 500f));
            MaxDistance.Suffix = "m";
        }

        public override string Id => "esp";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public BoolOption ShowFish { get; }

        public BoolOption ShowPlayers { get; }

        public ChoiceOption BoxMode { get; }

        public ChoiceOption Tracers { get; }

        public BoolOption ShowName { get; }

        public BoolOption ShowDistance { get; }

        public BoolOption ShowHealth { get; }

        public FloatOption MaxDistance { get; }

        public override void Tick()
        {
            if (!IsActive || GameState.LocalPlayer == null)
            {
                _creatures.Clear();
                _playerBounds.Clear();
                _nextSweep = 0f;
                return;
            }

            if (Time.unscaledTime < _nextSweep)
            {
                return;
            }

            _nextSweep = Time.unscaledTime + SweepInterval;
            _playerBounds.Clear();

            if (ShowFish.Value)
            {
                SweepCreatures();
            }
            else
            {
                _creatures.Clear();
            }
        }

        public override void DrawOverlay()
        {
            if (!GameState.TryGetLocalPlayer(out var localPlayer))
            {
                return;
            }

            var camera = GameState.ActiveCamera;
            if (!(bool)camera || !(bool)localPlayer.Transform)
            {
                return;
            }

            Skin.Ensure(UiSettings.Scale);

            var origin = localPlayer.Transform.position;
            var boxMode = (EspBoxMode)BoxMode.Index;
            var tracerMode = (EspTracerMode)Tracers.Index;

            if (ShowFish.Value)
            {
                DrawCreatures(camera, origin, boxMode, tracerMode);
            }

            if (ShowPlayers.Value)
            {
                DrawPlayers(camera, origin, localPlayer, boxMode, tracerMode);
            }
        }

        private void DrawCreatures(UnityEngine.Camera camera, Vector3 origin, EspBoxMode boxMode, EspTracerMode tracerMode)
        {
            var maxDistance = MaxDistance.Value;
            for (var index = 0; index < _creatures.Count; index++)
            {
                var marker = _creatures[index];
                var creature = marker.Creature;
                if (!(bool)creature)
                {
                    continue;
                }

                var position = creature.transform.position;
                var distance = Vector3.Distance(origin, position);
                if (distance > maxDistance)
                {
                    continue;
                }

                BuildLines(marker.Name, distance, creature.Hp, marker.MaxHp);

                EspPainter.Draw(
                    camera,
                    position,
                    marker.Bounds,
                    Tint(Palette.Accent, distance, maxDistance),
                    _lines,
                    boxMode,
                    tracerMode);
            }
        }

        private void DrawPlayers(
            UnityEngine.Camera camera,
            Vector3 origin,
            global::Player localPlayer,
            EspBoxMode boxMode,
            EspTracerMode tracerMode)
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

                var vitals = player.Vitals;
                var hasVitals = (bool)vitals;
                BuildLines(player.SteamName, distance, hasVitals ? vitals.Health : 0, hasVitals ? PlayerMaxHealth : 0);

                EspPainter.Draw(
                    camera,
                    position,
                    ResolvePlayerBounds(player),
                    Tint(Palette.Success, distance, maxDistance),
                    _lines,
                    boxMode,
                    tracerMode);
            }
        }

        private void BuildLines(string name, float distance, int health, int maxHealth)
        {
            _lines.Clear();

            if (ShowName.Value && !string.IsNullOrEmpty(name))
            {
                _lines.Add(name);
            }

            if (ShowDistance.Value)
            {
                _lines.Add(EspLabels.Distance(distance));
            }

            if (ShowHealth.Value && maxHealth > 0)
            {
                _lines.Add(EspLabels.Health(health, maxHealth));
            }
        }

        private EspBoundsSource ResolvePlayerBounds(global::Player player)
        {
            if (_playerBounds.TryGetValue(player, out var source))
            {
                return source;
            }

            source = EspBoundsSource.Resolve(player.Transform);
            _playerBounds[player] = source;
            return source;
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

                _creatures.Add(new CreatureMarker(
                    creature,
                    creature.GetName(),
                    creature.MaxHp,
                    EspBoundsSource.Resolve(creature.transform)));
            }
        }

        private static Color Tint(Color colour, float distance, float maxDistance)
        {
            var fraction = maxDistance <= 0f ? 0f : Mathf.Clamp01(distance / maxDistance);
            return Palette.Fade(colour, Mathf.Lerp(NearAlpha, FarAlpha, fraction));
        }

        private readonly struct CreatureMarker
        {
            public CreatureMarker(global::Creature creature, string name, int maxHp, EspBoundsSource bounds)
            {
                Creature = creature;
                Name = name;
                MaxHp = maxHp;
                Bounds = bounds;
            }

            public global::Creature Creature { get; }

            public string Name { get; }

            public int MaxHp { get; }

            public EspBoundsSource Bounds { get; }
        }
    }
}
