using FishyClient.Core;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Player.DamageOverride
{
    public sealed class DamageOverrideFeature : Feature
    {
        public DamageOverrideFeature()
        {
            DamageMultiplier = Register(new FloatOption("damageMultiplier", 5f, 1f, 50f));
            DamageMultiplier.Suffix = "x";

            CreaturesOnly = Register(new BoolOption("creaturesOnly", true));
        }

        public FloatOption DamageMultiplier { get; }

        public BoolOption CreaturesOnly { get; }

        public override string Id => "damageOverride";

        public override FeatureCategory Category => FeatureCategory.Player;

        public int Amplify(int damage) => Mathf.RoundToInt(damage * DamageMultiplier.Value);

        public int Reduce(int damage) => Mathf.RoundToInt(damage / DamageMultiplier.Value);
    }
}
