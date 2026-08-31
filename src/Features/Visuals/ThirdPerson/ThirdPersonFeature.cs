using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Visuals.ThirdPerson
{
    public sealed class ThirdPersonFeature : Feature
    {
        public ThirdPersonFeature()
        {
            Distance = Register(new FloatOption("distance", 3f, 1f, 10f));
            Distance.Suffix = "m";

            Height = Register(new FloatOption("height", 0.5f, 0f, 4f));
            Height.Suffix = "m";

            Collide = Register(new BoolOption("collide", true));
        }

        public override string Id => "thirdPerson";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public FloatOption Distance { get; }

        public FloatOption Height { get; }

        public BoolOption Collide { get; }
    }
}
