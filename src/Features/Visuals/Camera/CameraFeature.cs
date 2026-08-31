using FishyClient.Core;
using FishyClient.Options;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Visuals.Camera
{
    public sealed class CameraFeature : Feature
    {
        private static readonly AccessTools.FieldRef<float> GameFieldOfView =
            AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(PlayerCamera), "_origFov"));

        private static readonly AccessTools.FieldRef<float> GameSensitivity =
            AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(PlayerCamera), "_sensitivity"));

        private float _restoreFieldOfView;
        private float _appliedFieldOfView;
        private bool _fieldOfViewOverridden;
        private float _restoreSensitivity;
        private float _appliedSensitivity;
        private bool _sensitivityOverridden;

        public CameraFeature()
        {
            OverrideFieldOfView = Register(new BoolOption("overrideFieldOfView"));
            FieldOfView = Register(new FloatOption("fieldOfView", 90f, 40f, 150f));
            FieldOfView.VisibleWhen = () => OverrideFieldOfView.Value;

            OverrideSensitivity = Register(new BoolOption("overrideSensitivity"));
            Sensitivity = Register(new FloatOption("sensitivity", 1f, 0.1f, 10f));
            Sensitivity.VisibleWhen = () => OverrideSensitivity.Value;
        }

        public override string Id => "camera";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public BoolOption OverrideFieldOfView { get; }

        public FloatOption FieldOfView { get; }

        public BoolOption OverrideSensitivity { get; }

        public FloatOption Sensitivity { get; }

        public override void Tick()
        {
            DriveFieldOfView(IsActive && OverrideFieldOfView.Value);
            DriveSensitivity(IsActive && OverrideSensitivity.Value);
        }

        private void DriveFieldOfView(bool wanted)
        {
            if (!wanted)
            {
                if (_fieldOfViewOverridden)
                {
                    PlayerCamera.SetFOV(_restoreFieldOfView);
                    _fieldOfViewOverridden = false;
                }

                return;
            }

            var current = GameFieldOfView();
            if (current <= 0f)
            {
                return;
            }

            if (!_fieldOfViewOverridden || !Mathf.Approximately(current, _appliedFieldOfView))
            {
                _restoreFieldOfView = current;
            }

            if (Mathf.Approximately(current, FieldOfView.Value))
            {
                return;
            }

            PlayerCamera.SetFOV(FieldOfView.Value);
            _appliedFieldOfView = FieldOfView.Value;
            _fieldOfViewOverridden = true;
        }

        private void DriveSensitivity(bool wanted)
        {
            if (!wanted)
            {
                if (_sensitivityOverridden)
                {
                    PlayerCamera.SetSensitivity(_restoreSensitivity);
                    _sensitivityOverridden = false;
                }

                return;
            }

            var current = GameSensitivity();
            if (!_sensitivityOverridden || !Mathf.Approximately(current, _appliedSensitivity))
            {
                _restoreSensitivity = current;
            }

            if (Mathf.Approximately(current, Sensitivity.Value))
            {
                return;
            }

            PlayerCamera.SetSensitivity(Sensitivity.Value);
            _appliedSensitivity = Sensitivity.Value;
            _sensitivityOverridden = true;
        }
    }
}
