using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Online.PuppetShow
{
    public sealed class PuppetShowFeature : Feature
    {
        private readonly List<global::Player> _targets = new List<global::Player>();
        private readonly List<global::Player> _puppets = new List<global::Player>();

        private float _nextPulse;
        private bool _crouched;

        public PuppetShowFeature()
        {
            Target = Register(new DynamicChoiceOption("target", PlayerTargets.CurrentLabels));
            ForceCrouch = Register(new BoolOption("forceCrouch"));
            ForceChew = Register(new BoolOption("forceChew"));

            Interval = Register(new FloatOption("interval", 0.5f, 0.1f, 3f));
            Interval.Suffix = "s";
        }

        public override string Id => "puppetShow";

        public override FeatureCategory Category => FeatureCategory.Online;

        public DynamicChoiceOption Target { get; }

        public BoolOption ForceCrouch { get; }

        public BoolOption ForceChew { get; }

        public FloatOption Interval { get; }

        public override void OnInitialized()
        {
            ForceCrouch.Changed += HandleForceCrouchChanged;
            ForceChew.Changed += HandleForceChewChanged;
        }

        public override void Tick()
        {
            if (!IsActive || Time.unscaledTime < _nextPulse)
            {
                return;
            }

            _nextPulse = Time.unscaledTime + Interval.Value;

            var server = ResolveServer();
            if (server == null)
            {
                return;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: false, _targets);
            ReleaseDroppedPuppets(server);

            _crouched = !_crouched;

            for (var index = 0; index < _targets.Count; index++)
            {
                var target = _targets[index];
                if (!(bool)target)
                {
                    continue;
                }

                if (ForceCrouch.Value)
                {
                    server.UpdatePlayerCrouching(target, _crouched);
                }

                if (ForceChew.Value)
                {
                    server.ToggleEatCreature(target, true);
                }

                if (!_puppets.Contains(target))
                {
                    _puppets.Add(target);
                }
            }
        }

        protected override void OnActivated()
        {
            _nextPulse = 0f;
            _crouched = false;

            if (!GameState.IsInGame)
            {
                return;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: false, _targets);
            if (_targets.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
            }
        }

        protected override void OnDeactivated()
        {
            var server = ResolveServer();
            if (server != null)
            {
                for (var index = 0; index < _puppets.Count; index++)
                {
                    Release(server, _puppets[index]);
                }
            }

            _puppets.Clear();
        }

        private static Server ResolveServer()
        {
            return (bool)Server.Instance ? Server.Instance : null;
        }

        private static void Release(Server server, global::Player puppet)
        {
            if (!(bool)puppet)
            {
                return;
            }

            server.UpdatePlayerCrouching(puppet, false);
            server.ToggleEatCreature(puppet, false);
        }

        private void HandleForceCrouchChanged()
        {
            if (ForceCrouch.Value)
            {
                return;
            }

            var server = ResolveServer();
            if (server == null)
            {
                return;
            }

            for (var index = 0; index < _puppets.Count; index++)
            {
                var puppet = _puppets[index];
                if ((bool)puppet)
                {
                    server.UpdatePlayerCrouching(puppet, false);
                }
            }
        }

        private void HandleForceChewChanged()
        {
            if (ForceChew.Value)
            {
                return;
            }

            var server = ResolveServer();
            if (server == null)
            {
                return;
            }

            for (var index = 0; index < _puppets.Count; index++)
            {
                var puppet = _puppets[index];
                if ((bool)puppet)
                {
                    server.ToggleEatCreature(puppet, false);
                }
            }
        }

        private void ReleaseDroppedPuppets(Server server)
        {
            for (var index = _puppets.Count - 1; index >= 0; index--)
            {
                var puppet = _puppets[index];
                if (_targets.Contains(puppet))
                {
                    continue;
                }

                Release(server, puppet);
                _puppets.RemoveAt(index);
            }
        }
    }
}
