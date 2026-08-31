using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Economy.FreeShopping
{
    public sealed class FreeShoppingFeature : Feature
    {
        public FreeShoppingFeature()
        {
            FreeBaits = Register(new BoolOption("freeBaits", true));
            FreeItems = Register(new BoolOption("freeItems", true));
            FreeBoatUpgrades = Register(new BoolOption("freeBoatUpgrades", true));
        }

        public override string Id => "freeShopping";

        public override FeatureCategory Category => FeatureCategory.Economy;

        public BoolOption FreeBaits { get; }

        public BoolOption FreeItems { get; }

        public BoolOption FreeBoatUpgrades { get; }

        public bool BypassesPriceGate => IsActive
                                         && (FreeBaits.Value || FreeItems.Value || FreeBoatUpgrades.Value);
    }
}
