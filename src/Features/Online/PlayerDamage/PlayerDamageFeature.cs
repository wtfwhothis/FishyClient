using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Online.PlayerDamage
{
    public sealed class PlayerDamageFeature : Feature
    {
        private const byte ImpactDamageType = 1;

        private readonly List<global::Player> _targets = new List<global::Player>();

        public PlayerDamageFeature()
            : base(true)
        {
            Target = Register(new DynamicChoiceOption("target", PlayerTargets.CurrentLabels));
            DamageAmount = Register(new IntOption("damageAmount", 25, 1, 100));
            KnockbackForce = Register(new FloatOption("knockbackForce", 0f, 0f, 60f));
            ApplyDamage = Register(new CommandOption("applyDamage", Execute));

            ApplyDamage.EnabledWhen = () => IsActive;
        }

        public override string Id => "playerDamage";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Target { get; }

        public IntOption DamageAmount { get; }

        public FloatOption KnockbackForce { get; }

        public CommandOption ApplyDamage { get; }

        private void Execute()
        {
            if (!PlayerTargets.TryPrepare(out var server, out var local))
            {
                return;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: false, _targets);
            if (_targets.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return;
            }

            var origin = local.Transform.position;
            for (var index = 0; index < _targets.Count; index++)
            {
                var target = _targets[index];
                if (!(bool)target.Transform)
                {
                    continue;
                }

                var position = target.Transform.position;
                server.HitPlayer(target, DamageAmount.Value, ResolveForce(origin, position), position, ImpactDamageType, null);
            }

            Notifier.Push(Strings.Format("notify.playersDamaged", _targets.Count), NotificationKind.Success);
        }

        private Vector3 ResolveForce(Vector3 origin, Vector3 position)
        {
            var strength = KnockbackForce.Value;
            if (strength <= 0.01f)
            {
                return Vector3.zero;
            }

            var direction = position - origin;
            direction.y = 0f;
            direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.forward;

            return direction * strength + Vector3.up * (strength * 0.35f);
        }
    }
}
