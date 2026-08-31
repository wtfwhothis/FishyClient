using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Fun.RadioHijack
{
    public sealed class RadioHijackFeature : Feature
    {
        private readonly List<Radio> _radios = new List<Radio>();

        public RadioHijackFeature()
            : base(true)
        {
            Frequency = Register(new FloatOption("frequency", 100f, 88f, 108f));
            Frequency.Suffix = " FM";

            TuneNearest = Register(new CommandOption("tuneNearest", ExecuteTuneNearest));
            TuneAll = Register(new CommandOption("tuneAll", ExecuteTuneAll));

            TuneNearest.EnabledWhen = () => GameState.IsInGame;
            TuneAll.EnabledWhen = () => GameState.IsInGame;
        }

        public override string Id => "radioHijack";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override bool IsToggleable => false;

        public FloatOption Frequency { get; }

        public CommandOption TuneNearest { get; }

        public CommandOption TuneAll { get; }

        private static bool TryPrepare(out Server server, out Vector3 origin)
        {
            server = (bool)Server.Instance ? Server.Instance : null;
            origin = Vector3.zero;

            var local = GameState.LocalPlayer;
            if (server == null || local == null || !(bool)local.Transform)
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return false;
            }

            origin = local.Transform.position;
            return true;
        }

        private static void Report(int tuned, int held)
        {
            Notifier.Push(Strings.Format("notify.radiosTuned", tuned), NotificationKind.Success);

            if (held > 0)
            {
                Notifier.Push(Strings.Format("notify.radiosHeld", held), NotificationKind.Warning);
            }
        }

        private void ExecuteTuneNearest()
        {
            if (!TryPrepare(out var server, out var origin) || !Collect())
            {
                return;
            }

            var nearest = _radios[0];
            var bestDistance = (nearest.transform.position - origin).sqrMagnitude;

            for (var index = 1; index < _radios.Count; index++)
            {
                var candidate = _radios[index];
                var distance = (candidate.transform.position - origin).sqrMagnitude;
                if (distance >= bestDistance)
                {
                    continue;
                }

                bestDistance = distance;
                nearest = candidate;
            }

            server.SetRadioFrequency(nearest, Frequency.Value);
            Report(1, (bool)nearest.Holder ? 1 : 0);
        }

        private void ExecuteTuneAll()
        {
            if (!TryPrepare(out var server, out _) || !Collect())
            {
                return;
            }

            var held = 0;
            for (var index = 0; index < _radios.Count; index++)
            {
                var radio = _radios[index];
                server.SetRadioFrequency(radio, Frequency.Value);

                if ((bool)radio.Holder)
                {
                    held++;
                }
            }

            Report(_radios.Count, held);
        }

        private bool Collect()
        {
            _radios.Clear();

            foreach (var entry in ItemManager.Items)
            {
                var item = entry.Value;
                if (!(bool)item)
                {
                    continue;
                }

                var radio = item.Radio;
                if ((bool)radio && !radio.IsDeinitializing)
                {
                    _radios.Add(radio);
                }
            }

            if (_radios.Count != 0)
            {
                return true;
            }

            Notifier.Push(Strings.Get("notify.noRadios"), NotificationKind.Warning);
            return false;
        }
    }
}
