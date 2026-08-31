using FishyClient.Localization;
using FishyClient.Options;
using FishyClient.Ui.Animation;
using FishyClient.Ui.Theme;
using FishyClient.Ui.Widgets;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Rendering
{
    public sealed class OptionRow
    {
        private const float LabelRatio = 0.52f;

        private readonly Option _option;
        private readonly AnimatedValue _knob;

        public OptionRow(Option option)
        {
            _option = option;
            _knob = new AnimatedValue(option is BoolOption boolOption && boolOption.Value ? 1f : 0f);
        }

        public bool IsVisible => _option.IsVisible;

        public float Height => Metrics.OptionRowHeight;

        public void Tick(float delta)
        {
            if (_option is BoolOption boolOption)
            {
                _knob.Target = boolOption.Value ? 1f : 0f;
            }

            _knob.Tick(delta);
        }

        public void Draw(Rect rect, IKeyCaptureHost captureHost)
        {
            var labelWidth = rect.width * LabelRatio;
            var labelRect = new Rect(rect.x, rect.y, labelWidth, rect.height);
            var controlRect = new Rect(rect.x + labelWidth, rect.y, rect.width - labelWidth, rect.height);

            var label = _option.Id == "toggleKey" ? Strings.Get("ui.hotkey") : Strings.Get(_option.LabelKey);
            Painter.Label(labelRect, label, Skin.Body, Palette.TextSecondary);

            switch (_option)
            {
                case BoolOption boolOption:
                    DrawBool(controlRect, boolOption);
                    break;

                case FloatOption floatOption:
                    DrawFloat(controlRect, floatOption);
                    break;

                case IntOption intOption:
                    DrawInt(controlRect, intOption);
                    break;

                case ChoiceOption choiceOption:
                    DrawChoice(controlRect, choiceOption);
                    break;

                case DynamicChoiceOption dynamicChoiceOption:
                    DrawDynamicChoice(controlRect, dynamicChoiceOption);
                    break;

                case KeyOption keyOption:
                    DrawKey(controlRect, keyOption, captureHost);
                    break;

                case CommandOption commandOption:
                    DrawCommand(controlRect, commandOption);
                    break;

                case TextOption textOption:
                    DrawText(controlRect, textOption);
                    break;
            }
        }

        private void DrawBool(Rect rect, BoolOption option)
        {
            var toggleRect = new Rect(
                rect.xMax - Metrics.ToggleWidth,
                rect.y + (rect.height - Metrics.ToggleHeight) * 0.5f,
                Metrics.ToggleWidth,
                Metrics.ToggleHeight);

            if (ToggleSwitch.Draw(toggleRect, _knob))
            {
                option.Toggle();
            }
        }

        private void DrawFloat(Rect rect, FloatOption option)
        {
            var valueRect = new Rect(rect.xMax - 62f, rect.y, 62f, rect.height);
            var sliderRect = new Rect(rect.x, rect.y, rect.width - 70f, rect.height);

            if (SliderControl.Draw(sliderRect, option.Normalized, out var updated))
            {
                option.Value = Mathf.Lerp(option.Minimum, option.Maximum, updated);
            }

            Painter.Label(valueRect, option.DisplayValue, Skin.Readout, Palette.TextPrimary);
        }

        private void DrawInt(Rect rect, IntOption option)
        {
            var valueRect = new Rect(rect.xMax - 62f, rect.y, 62f, rect.height);
            var sliderRect = new Rect(rect.x, rect.y, rect.width - 70f, rect.height);

            if (SliderControl.Draw(sliderRect, option.Normalized, out var updated))
            {
                option.Value = Mathf.RoundToInt(Mathf.Lerp(option.Minimum, option.Maximum, updated));
            }

            Painter.Label(valueRect, option.DisplayValue, Skin.Readout, Palette.TextPrimary);
        }

        private void DrawChoice(Rect rect, ChoiceOption option)
        {
            var stepperRect = Inset(rect, 150f);
            var direction = StepperControl.Draw(stepperRect, Strings.Get(option.SelectedKey));
            if (direction != 0)
            {
                option.Cycle(direction);
            }
        }

        private void DrawDynamicChoice(Rect rect, DynamicChoiceOption option)
        {
            var stepperRect = Inset(rect, 196f);
            var direction = StepperControl.Draw(stepperRect, option.SelectedLabel);
            if (direction != 0)
            {
                option.Cycle(direction);
            }
        }

        private void DrawKey(Rect rect, KeyOption option, IKeyCaptureHost captureHost)
        {
            var capturing = captureHost.IsCapturing(option);
            var binderRect = Inset(rect, 110f);
            var label = capturing ? Strings.Get("ui.hotkeyPrompt") : option.DisplayValue;

            if (KeyBinder.Draw(binderRect, label, capturing))
            {
                captureHost.BeginCapture(option);
            }
        }

        private void DrawCommand(Rect rect, CommandOption option)
        {
            var buttonRect = Inset(rect, 150f);
            if (PushButton.Draw(buttonRect, Strings.Get(option.LabelKey), option.IsExecutable))
            {
                option.Execute();
            }
        }

        private void DrawText(Rect rect, TextOption option)
        {
            var height = Metrics.OptionRowHeight - 10f;
            var fieldRect = new Rect(rect.x, rect.y + (rect.height - height) * 0.5f, rect.width, height);
            var controlName = "fishyClient.text." + option.OwnerId + "." + option.Id;

            option.Value = TextInput.Draw(fieldRect, option.Value, option.Placeholder, controlName);
        }

        private static Rect Inset(Rect rect, float width)
        {
            var height = Metrics.OptionRowHeight - 10f;
            return new Rect(rect.xMax - width, rect.y + (rect.height - height) * 0.5f, width, height);
        }
    }
}
