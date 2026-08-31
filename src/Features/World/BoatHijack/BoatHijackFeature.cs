using FishyClient.Core;
using FishyClient.Features.Online;
using FishyClient.Localization;
using FishyClient.Options;
using Unity.Mathematics;

namespace FishyClient.Features.World.BoatHijack
{
    public sealed class BoatHijackFeature : Feature
    {
        public BoatHijackFeature()
            : base(true)
        {
            TakeDriverSeat = Register(new CommandOption("takeDriverSeat", ExecuteTakeDriverSeat));
            ReleaseDriverSeat = Register(new CommandOption("releaseDriverSeat", ExecuteReleaseDriverSeat));
            StopBoat = Register(new CommandOption("stopBoat", ExecuteStopBoat));
        }

        public override string Id => "boatHijack";

        public override FeatureCategory Category => FeatureCategory.World;

        public override bool IsToggleable => false;

        public CommandOption TakeDriverSeat { get; }

        public CommandOption ReleaseDriverSeat { get; }

        public CommandOption StopBoat { get; }

        private static bool TryPrepare(out Server server, out global::Player local)
        {
            if (!PlayerTargets.TryPrepare(out server, out local))
            {
                return false;
            }

            if (!(bool)BoatManager.Boat)
            {
                Notifier.Push(Strings.Get("notify.noBoat"), NotificationKind.Warning);
                return false;
            }

            return true;
        }

        private static bool HasDriver()
        {
            if ((bool)BoatManager.Boat.Driver)
            {
                return true;
            }

            Notifier.Push(Strings.Get("notify.noDriver"), NotificationKind.Warning);
            return false;
        }

        private void ExecuteTakeDriverSeat()
        {
            if (!TryPrepare(out var server, out var local))
            {
                return;
            }

            if ((bool)local.Holding && (bool)local.Holding.HeldItem)
            {
                Notifier.Push(Strings.Get("notify.handsNotEmpty"), NotificationKind.Warning);
                return;
            }

            server.SetDriver(null);
            server.SetDriver(local);
            Notifier.Push(Strings.Get("notify.wheelTaken"), NotificationKind.Success);
        }

        private void ExecuteReleaseDriverSeat()
        {
            if (!TryPrepare(out var server, out _) || !HasDriver())
            {
                return;
            }

            server.SetDriver(null);
            Notifier.Push(Strings.Get("notify.wheelReleased"), NotificationKind.Success);
        }

        private void ExecuteStopBoat()
        {
            if (!TryPrepare(out var server, out _) || !HasDriver())
            {
                return;
            }

            server.SendBoatInput((half)0f, (half)0f);
            Notifier.Push(Strings.Get("notify.boatStopped"), NotificationKind.Success);
        }
    }
}
