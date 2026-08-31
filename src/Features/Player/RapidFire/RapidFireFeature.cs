using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Player.RapidFire
{
    public sealed class RapidFireFeature : Feature
    {
        public RapidFireFeature()
        {
            IgnoreCooldown = Register(new BoolOption("ignoreCooldown", true));

            FireRateMultiplier = Register(new FloatOption("fireRateMultiplier", 2f, 1f, 10f));
            FireRateMultiplier.Suffix = "x";

            InfiniteAmmo = Register(new BoolOption("infiniteAmmo", true));

            InstantReload = Register(new BoolOption("instantReload", true));
        }

        public BoolOption IgnoreCooldown { get; }

        public FloatOption FireRateMultiplier { get; }

        public BoolOption InfiniteAmmo { get; }

        public BoolOption InstantReload { get; }

        public override string Id => "rapidFire";

        public override FeatureCategory Category => FeatureCategory.Player;
    }
}
