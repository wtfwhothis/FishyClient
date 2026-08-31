using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Fishing.FishWeight
{
    public sealed class FishWeightFeature : Feature
    {
        private const float MaximumRoll = 1.75f;

        public FishWeightFeature()
        {
            WeightMultiplier = Register(new FloatOption("weightMultiplier", 2f, 0.25f, 10f) { Suffix = "x" });
            ForceMaximum = Register(new BoolOption("forceMaximum", false));
            WeightMultiplier.VisibleWhen = () => !ForceMaximum.Value;
        }

        public override string Id => "fishWeight";

        public override FeatureCategory Category => FeatureCategory.Fishing;

        public override FeatureScope Scope => FeatureScope.Host;

        public FloatOption WeightMultiplier { get; }

        public BoolOption ForceMaximum { get; }

        public float ScaleRoll(float rolledWeight)
        {
            return ForceMaximum.Value ? MaximumRoll : rolledWeight * WeightMultiplier.Value;
        }
    }
}
