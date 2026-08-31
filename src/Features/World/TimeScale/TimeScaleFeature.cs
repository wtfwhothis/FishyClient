using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.World.TimeScale
{
    public sealed class TimeScaleFeature : Feature
    {
        private const float NormalScale = 1f;

        private float _defaultFixedDeltaTime;

        public TimeScaleFeature()
        {
            Scale = Register(new FloatOption("scale", NormalScale, 0.1f, 5f));
            Scale.Suffix = "x";
            ResetScale = Register(new CommandOption("resetScale", RestoreNormalScale));
            ResetScale.EnabledWhen = () => !Mathf.Approximately(Scale.Value, NormalScale);
        }

        public override string Id => "timeScale";

        public override FeatureCategory Category => FeatureCategory.World;

        public FloatOption Scale { get; }

        public CommandOption ResetScale { get; }

        public override void OnInitialized()
        {
            _defaultFixedDeltaTime = Time.fixedDeltaTime;
        }

        public override void Tick()
        {
            if (!IsActive)
            {
                return;
            }

            Apply(Scale.Value);
        }

        protected override void OnDeactivated()
        {
            Apply(NormalScale);
        }

        private void Apply(float scale)
        {
            Time.timeScale = scale;
            Time.fixedDeltaTime = _defaultFixedDeltaTime * scale;
        }

        private void RestoreNormalScale()
        {
            Scale.Value = NormalScale;
            Notifier.Push(Strings.Get("notify.timeScaleReset"), NotificationKind.Success);
        }
    }
}
