using System.Reflection;
using FishyClient.Features.Settings.QuickAccess;
using FishyClient.Input;
using FishyClient.Localization;
using FishyClient.Options;
using FishyClient.Persistence;
using FishyClient.Ui;
using FishyClient.Ui.Theme;
using MelonLoader;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FishyClient.Core
{
    public sealed class ModRuntime
    {
        private readonly MelonLogger.Instance _logger;
        private readonly HotkeyService _hotkeys = new HotkeyService();
        private readonly PreferenceStore _preferences = new PreferenceStore();
        private IUserInterface _userInterface;
        private bool _menuWasOpen;

        public ModRuntime(MelonLogger.Instance logger)
        {
            _logger = logger;
        }

        public HotkeyService Hotkeys => _hotkeys;

        public void Initialize()
        {
            FeatureRegistry.DiscoverAndRegister(Assembly.GetExecutingAssembly());
            _preferences.Bind(FeatureRegistry.All);

            _userInterface = new MenuController(_hotkeys);
            RegisterHotkeys();
            LocalizationAudit.Report(FeatureRegistry.All, _logger);

            _logger.Msg(Strings.Format("mod.ready", FeatureRegistry.All.Count));
        }

        public void Tick()
        {
            _hotkeys.Tick();
            FeatureRegistry.TickAll();
            Notifier.Prune();
            _userInterface?.Tick(Time.unscaledDeltaTime);

            var isOpen = _userInterface != null && _userInterface.IsOpen;
            if (_menuWasOpen && !isOpen)
            {
                _preferences.Save();
            }

            _menuWasOpen = isOpen;
        }

        public void Draw()
        {
            ThemeSync.Apply();
            FeatureRegistry.DrawOverlays();
            _userInterface?.Draw();
        }

        public void Shutdown()
        {
            _userInterface?.Close();
            _preferences.Save();
        }

        private void RegisterHotkeys()
        {
            if (UiSettings.MenuKey == null)
            {
                UiSettings.MenuKey = new KeyOption("menuKey", Key.F5);
                _logger.Warning("Menu key was not provided by the appearance feature, falling back to F5.");
            }

            _hotkeys.Register(UiSettings.MenuKey, () => _userInterface.Toggle());

            if (UiSettings.PanicKey != null)
            {
                _hotkeys.Register(UiSettings.PanicKey, QuickAccessFeature.DisableEveryToggle);
            }

            foreach (var feature in FeatureRegistry.All)
            {
                if (feature.ToggleKey == null)
                {
                    continue;
                }

                var captured = feature;
                _hotkeys.Register(feature.ToggleKey, () =>
                {
                    captured.Enabled.Toggle();
                    Notifier.Push(
                        Strings.Format(
                            captured.Enabled.Value ? "notify.featureEnabled" : "notify.featureDisabled",
                            Strings.Get(captured.NameKey)),
                        captured.Enabled.Value ? NotificationKind.Success : NotificationKind.Info);
                });
            }
        }
    }
}
