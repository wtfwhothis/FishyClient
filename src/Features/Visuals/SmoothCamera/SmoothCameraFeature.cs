using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Visuals.SmoothCamera
{
    public sealed class SmoothCameraFeature : Feature
    {
        public SmoothCameraFeature()
        {
            Smoothing = Register(new FloatOption("smoothing", 0.5f, 0f, 1f));
            SmoothYaw = Register(new BoolOption("smoothYaw"));
        }

        public override string Id => "smoothCamera";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public FloatOption Smoothing { get; }

        public BoolOption SmoothYaw { get; }
    }
}