using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Fishing.FightAssist
{
    public sealed class FightAssistFeature : Feature
    {
        public FightAssistFeature()
        {
            StruggleMultiplier = Register(new FloatOption("struggleMultiplier", 0.25f, 0f, 2f) { Suffix = "x" });
        }

        public override string Id => "fightAssist";

        public override FeatureCategory Category => FeatureCategory.Fishing;

        public FloatOption StruggleMultiplier { get; }
    }
}
