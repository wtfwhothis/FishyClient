using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;

namespace FishyClient.Features.Economy.Money
{
    public sealed class MoneyFeature : Feature
    {
        public MoneyFeature()
            : base(true)
        {
            AlwaysAfford = Register(new BoolOption("alwaysAfford", false));
            GrantAmount = Register(new IntOption("grantAmount", 10000, 1000, 1000000));
            GrantMoney = Register(new CommandOption("grantMoney", Grant));
        }

        public override string Id => "money";

        public override FeatureCategory Category => FeatureCategory.Economy;

        public override FeatureScope Scope => FeatureScope.Host;

        public override bool IsToggleable => false;

        public BoolOption AlwaysAfford { get; }

        public IntOption GrantAmount { get; }

        public CommandOption GrantMoney { get; }

        private void Grant()
        {
            if (!GameState.IsHost)
            {
                Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
                return;
            }

            var amount = GrantAmount.Value;
            MoneyManager.AddMoney(amount, GameState.LocalPlayer);
            Notifier.Push(Strings.Format("notify.moneyGranted", amount), NotificationKind.Success);
        }
    }
}
