using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Fishing.InstantBite
{
    public sealed class InstantBiteFeature : Feature
    {
        public InstantBiteFeature()
        {
            BiteDelay = Register(new FloatOption("biteDelay", 0.5f, 0f, 15f) { Suffix = "s" });
            IgnoreReelRequirement = Register(new BoolOption("ignoreReelRequirement", true));
        }

        public override string Id => "instantBite";

        public override FeatureCategory Category => FeatureCategory.Fishing;

        public override FeatureScope Scope => FeatureScope.Host;

        public FloatOption BiteDelay { get; }

        public BoolOption IgnoreReelRequirement { get; }
    }
}
