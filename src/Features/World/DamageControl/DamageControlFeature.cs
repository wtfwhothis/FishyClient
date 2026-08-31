using FishyClient.Core;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.World.DamageControl
{
    public sealed class DamageControlFeature : Feature
    {
        private const int MinimumDamage = 1;
        private const int MaximumDamage = 1000000;

        public DamageControlFeature()
        {
            DamageMultiplier = Register(new FloatOption("damageMultiplier", 5f, 1f, 100f));
            DamageMultiplier.Suffix = "x";
            OneHitCatch = Register(new BoolOption("oneHitCatch", false));
            DamageMultiplier.VisibleWhen = () => !OneHitCatch.Value;
        }

        public override string Id => "damageControl";

        public override FeatureCategory Category => FeatureCategory.World;

        public FloatOption DamageMultiplier { get; }

        public BoolOption OneHitCatch { get; }

        public int ResolveDamage(Creature creature, int damage)
        {
            if (OneHitCatch.Value && (bool)creature)
            {
                return Mathf.Max(creature.Hp, MinimumDamage);
            }

            var scaled = Mathf.Clamp(damage * DamageMultiplier.Value, MinimumDamage, MaximumDamage);
            return Mathf.RoundToInt(scaled);
        }
    }
}
