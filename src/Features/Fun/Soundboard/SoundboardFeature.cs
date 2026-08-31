using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.Soundboard
{
    public sealed class SoundboardFeature : Feature
    {
        private static readonly AccessTools.FieldRef<SettingsInstance> SettingsSingleton =
            AccessTools.StaticFieldRefAccess<SettingsInstance>(
                AccessTools.Field(typeof(SettingsInstance), "_instance"));

        private readonly List<string> _clipNames = new List<string>();

        private AudioClip[] _cachedSource;

        public SoundboardFeature()
            : base(true)
        {
            Clip = Register(new DynamicChoiceOption("clip", CurrentClipNames));

            Volume = Register(new FloatOption("volume", 1f, 0.1f, 3f));
            Volume.Suffix = "x";

            Play = Register(new CommandOption("play", ExecutePlay));
            PlayAtPlayer = Register(new CommandOption("playAtPlayer", ExecutePlayAtPlayer));

            Play.EnabledWhen = () => Clip.Count > 0;
            PlayAtPlayer.EnabledWhen = () => Clip.Count > 0;
        }

        public override string Id => "soundboard";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Clip { get; }

        public FloatOption Volume { get; }

        public CommandOption Play { get; }

        public CommandOption PlayAtPlayer { get; }

        private static AudioClip[] ResolveClipSource()
        {
            var singleton = SettingsSingleton();
            if (!(bool)singleton)
            {
                return null;
            }

            var preset = SettingsInstance.Settings;
            return (bool)preset ? preset.ClipsInPath : null;
        }

        private IReadOnlyList<string> CurrentClipNames()
        {
            var source = ResolveClipSource();
            if (source == _cachedSource)
            {
                return _clipNames;
            }

            _cachedSource = source;
            _clipNames.Clear();

            if (source == null)
            {
                return _clipNames;
            }

            for (var index = 0; index < source.Length; index++)
            {
                var clip = source[index];
                if ((bool)clip)
                {
                    _clipNames.Add(clip.name);
                }
            }

            return _clipNames;
        }

        private void ExecutePlay()
        {
            AudioManager.PlayGlobalClip(
                Clip.SelectedLabel,
                variation: false,
                volume: Volume.Value,
                minDelay: 0f);
        }

        private void ExecutePlayAtPlayer()
        {
            if (!GameState.TryGetLocalPlayer(out var local) || !(bool)local.Transform)
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return;
            }

            AudioManager.PlayClipAt(
                Clip.SelectedLabel,
                local.Transform.position,
                variation: false,
                distance: AudioDistance.Long,
                volume: Volume.Value,
                minDelay: 0f);
        }
    }
}
