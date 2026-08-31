using FishyClient.Core;
using FishyClient.Options;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FishyClient.Features.Visuals.VisualFx
{
    public sealed class VisualFxFeature : Feature
    {
        private const float HueSpan = 360f;
        private const float HueCenter = 180f;

        private ColorAdjustments _adjustments;
        private float _originalSaturation;
        private bool _originalSaturationOverridden;
        private float _originalContrast;
        private bool _originalContrastOverridden;
        private float _originalHueShift;
        private bool _originalHueShiftOverridden;

        public VisualFxFeature()
        {
            Saturation = Register(new FloatOption("saturation", 0f, -100f, 100f));
            Contrast = Register(new FloatOption("contrast", 0f, -100f, 100f));
            Disco = Register(new BoolOption("disco"));
            DiscoSpeed = Register(new FloatOption("discoSpeed", 1f, 0.1f, 5f));
            DiscoSpeed.VisibleWhen = () => Disco.Value;
        }

        public override string Id => "visualFx";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public FloatOption Saturation { get; }

        public FloatOption Contrast { get; }

        public BoolOption Disco { get; }

        public FloatOption DiscoSpeed { get; }

        public override void OnInitialized()
        {
            Disco.Changed += HandleDiscoChanged;
        }

        public override void Tick()
        {
            if (!IsActive || !TryResolveAdjustments())
            {
                return;
            }

            _adjustments.saturation.Override(Saturation.Value);
            _adjustments.contrast.Override(Contrast.Value);

            if (Disco.Value)
            {
                _adjustments.hueShift.Override(
                    Mathf.Repeat(Time.time * DiscoSpeed.Value * HueSpan, HueSpan) - HueCenter);
            }
        }

        protected override void OnDeactivated()
        {
            if ((bool)_adjustments)
            {
                _adjustments.saturation.value = _originalSaturation;
                _adjustments.saturation.overrideState = _originalSaturationOverridden;
                _adjustments.contrast.value = _originalContrast;
                _adjustments.contrast.overrideState = _originalContrastOverridden;
                RestoreHueShift();
            }

            _adjustments = null;
        }

        private void HandleDiscoChanged()
        {
            if (!Disco.Value && (bool)_adjustments)
            {
                RestoreHueShift();
            }
        }

        private void RestoreHueShift()
        {
            _adjustments.hueShift.value = _originalHueShift;
            _adjustments.hueShift.overrideState = _originalHueShiftOverridden;
        }

        private bool TryResolveAdjustments()
        {
            if ((bool)_adjustments)
            {
                return true;
            }

            if (!GameState.IsInGame)
            {
                return false;
            }

            var volume = GameInfo.GlobalVolume;
            if (!(bool)volume || !volume.profile.TryGet<ColorAdjustments>(out _adjustments))
            {
                return false;
            }

            _originalSaturation = _adjustments.saturation.value;
            _originalSaturationOverridden = _adjustments.saturation.overrideState;
            _originalContrast = _adjustments.contrast.value;
            _originalContrastOverridden = _adjustments.contrast.overrideState;
            _originalHueShift = _adjustments.hueShift.value;
            _originalHueShiftOverridden = _adjustments.hueShift.overrideState;
            return true;
        }
    }
}
