using System.Collections.Generic;
using System.Linq;
using FishyClient.Core;
using FishyClient.Input;
using FishyClient.Localization;
using FishyClient.Options;
using FishyClient.Ui.Animation;
using FishyClient.Ui.Rendering;
using FishyClient.Ui.Theme;
using FishyClient.Ui.Widgets;
using UnityEngine;
using UnityEngine.InputSystem;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui
{
    public sealed class MenuController : IUserInterface, IKeyCaptureHost
    {
        private const string SearchControlName = "fishyClientSearch";

        private readonly HotkeyService _hotkeys;
        private readonly Sidebar _sidebar = new Sidebar();
        private readonly ScrollPane _scroll = new ScrollPane();
        private readonly List<FeatureCard> _cards;
        private readonly AnimatedValue _open = new AnimatedValue(0f, 16f);

        private KeyOption _capturing;
        private CursorLockMode _previousLockMode = CursorLockMode.Locked;
        private bool _previousCursorVisible;
        private string _query = string.Empty;
        private FeatureCategory _lastCategory;

        public MenuController(HotkeyService hotkeys)
        {
            _hotkeys = hotkeys;
            _cards = FeatureRegistry.All.Select(feature => new FeatureCard(feature)).ToList();
            _lastCategory = _sidebar.Selected;
        }

        public bool IsOpen { get; private set; }

        public void Toggle()
        {
            if (IsOpen)
            {
                Close();
                return;
            }

            _previousLockMode = Cursor.lockState;
            _previousCursorVisible = Cursor.visible;
            IsOpen = true;
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            IsOpen = false;
            _capturing = null;
            _hotkeys.IsCapturing = false;
            Cursor.lockState = _previousLockMode;
            Cursor.visible = _previousCursorVisible;
        }

        public void Tick(float unscaledDelta)
        {
            UiSettings.IsMenuOpen = IsOpen;
            _open.Target = IsOpen ? 1f : 0f;
            _open.Tick(unscaledDelta);

            if (IsOpen)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                TickCapture();
            }

            if (_sidebar.Selected != _lastCategory)
            {
                _lastCategory = _sidebar.Selected;
                _scroll.Reset();
            }

            _sidebar.Tick(unscaledDelta);
            _scroll.Tick(unscaledDelta);

            for (var index = 0; index < _cards.Count; index++)
            {
                _cards[index].Tick(unscaledDelta);
            }
        }

        public void Draw()
        {
            if (UiSettings.ShowNotifications)
            {
                NotificationLayer.Draw(UiSettings.Scale);
            }

            var progress = Easing.OutCubic(_open.Current);
            if (progress <= 0.004f)
            {
                return;
            }

            Painter.Alpha = progress;
            DrawWindow(progress);
            Painter.Alpha = 1f;
        }

        public bool IsCapturing(KeyOption option)
        {
            return _capturing == option;
        }

        public void BeginCapture(KeyOption option)
        {
            _capturing = option;
            _hotkeys.IsCapturing = true;
        }

        private void TickCapture()
        {
            if (_capturing == null)
            {
                return;
            }

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[Key.Escape].wasPressedThisFrame)
            {
                _capturing = null;
                _hotkeys.IsCapturing = false;
                return;
            }

            var pressed = HotkeyService.ReadPressedKey();
            if (pressed == Key.None)
            {
                return;
            }

            _capturing.Value = pressed;
            _capturing = null;
            _hotkeys.IsCapturing = false;
        }

        private void DrawWindow(float progress)
        {
            Painter.Fill(new Rect(0f, 0f, Screen.width, Screen.height), Palette.Backdrop);

            var scale = UiSettings.Scale * Mathf.Lerp(0.985f, 1f, progress);
            var size = new Vector2(Metrics.WindowWidth * scale, Metrics.WindowHeight * scale);
            var origin = new Vector2(
                (Screen.width - size.x) * 0.5f,
                (Screen.height - size.y) * 0.5f + (1f - progress) * 10f);

            var windowRect = new Rect(origin.x, origin.y, size.x, size.y);

            Painter.Shadow(windowRect, Metrics.WindowRadius, 4, 5f);
            Painter.Panel(windowRect, Palette.Window, Palette.BorderStrong, Metrics.WindowRadius);

            var sidebarRect = new Rect(windowRect.x, windowRect.y, Metrics.SidebarWidth * scale, windowRect.height);
            _sidebar.Draw(sidebarRect);

            var contentRect = new Rect(
                sidebarRect.xMax,
                windowRect.y,
                windowRect.width - sidebarRect.width,
                windowRect.height);

            DrawContent(contentRect);

            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            {
                Close();
                Event.current.Use();
            }
        }

        private void DrawContent(Rect rect)
        {
            var headerRect = new Rect(rect.x, rect.y, rect.width, Metrics.HeaderHeight);
            DrawHeader(headerRect);

            var footerRect = new Rect(rect.x, rect.yMax - Metrics.FooterHeight, rect.width, Metrics.FooterHeight);
            DrawStatusStrip(footerRect);

            var viewport = new Rect(
                rect.x,
                headerRect.yMax,
                rect.width,
                rect.height - Metrics.HeaderHeight - Metrics.FooterHeight);

            DrawRows(viewport);
        }

        private void DrawHeader(Rect rect)
        {
            var titleRect = new Rect(rect.x + Metrics.Gutter, rect.y + 24f, rect.width * 0.4f, 22f);
            Painter.Label(
                titleRect,
                Strings.Get($"category.{CategoryKey()}"),
                Skin.SectionTitle,
                Palette.TextPrimary);

            var searchRect = new Rect(rect.xMax - Metrics.Gutter - 190f, rect.y + 25f, 190f, 24f);
            _query = TextInput.Draw(searchRect, _query, Strings.Get("ui.search"), SearchControlName);

            Painter.Fill(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), Palette.Rule);
        }

        private void DrawStatusStrip(Rect rect)
        {
            Painter.Fill(new Rect(rect.x, rect.y, rect.width, 1f), Palette.Rule);

            string statusKey;
            Color statusColor;

            if (!GameState.IsInGame)
            {
                statusKey = "ui.status.offline";
                statusColor = Palette.TextMuted;
            }
            else if (GameState.IsHost)
            {
                statusKey = "ui.status.hosting";
                statusColor = Palette.Success;
            }
            else
            {
                statusKey = "ui.status.client";
                statusColor = Palette.Accent;
            }

            var dotRect = new Rect(rect.x + Metrics.Gutter, rect.y + (rect.height - 5f) * 0.5f, 5f, 5f);
            Painter.Fill(dotRect, statusColor);

            var statusRect = new Rect(dotRect.xMax + 8f, rect.y, 150f, rect.height);
            Painter.Label(statusRect, Strings.Get(statusKey).ToUpperInvariant(), Skin.Badge, statusColor);

            var activeCount = FeatureRegistry.All.Count(feature => feature.IsToggleable && feature.IsActive);
            var countRect = new Rect(statusRect.x + 96f, rect.y, 140f, rect.height);
            Painter.Label(
                countRect,
                Strings.Format("ui.activeCount", activeCount).ToUpperInvariant(),
                Skin.Badge,
                Palette.TextMuted);

            var keyName = UiSettings.MenuKey == null ? "F5" : UiSettings.MenuKey.DisplayValue;
            var hintRect = new Rect(rect.x, rect.y, rect.width - Metrics.Gutter, rect.height);
            Painter.Label(
                hintRect,
                Strings.Format("ui.footer", keyName).ToUpperInvariant(),
                Skin.BadgeRight,
                Palette.TextMuted);
        }

        private void DrawRows(Rect viewport)
        {
            var query = _query.Trim().ToLowerInvariant();
            var visible = _cards
                .Where(card => card.Feature.Category == _sidebar.Selected && card.Matches(query))
                .OrderBy(card => card.Feature.IsToggleable ? 0 : 1)
                .ThenBy(card => Strings.Get(card.Feature.NameKey))
                .ToList();

            var rowWidth = viewport.width - Metrics.ScrollbarWidth - Metrics.RowMargin * 2f;
            var contentHeight = Metrics.RowGap;

            for (var index = 0; index < visible.Count; index++)
            {
                visible[index].Measure(rowWidth);
                contentHeight += visible[index].Height + Metrics.RowGap;
            }

            _scroll.HandleInput(viewport, contentHeight);

            GUI.BeginClip(viewport);

            if (visible.Count == 0)
            {
                Painter.Label(
                    new Rect(0f, 46f, viewport.width, 20f),
                    Strings.Get("ui.searchEmpty"),
                    Skin.Centered,
                    Palette.TextMuted);
            }

            var cursor = Metrics.RowGap - _scroll.Offset;

            for (var index = 0; index < visible.Count; index++)
            {
                var card = visible[index];
                var cardRect = new Rect(Metrics.RowMargin, cursor, rowWidth, card.Height);

                if (cardRect.yMax >= -20f && cardRect.y <= viewport.height + 20f)
                {
                    card.Draw(cardRect, this);
                }

                cursor += card.Height + Metrics.RowGap;
            }

            GUI.EndClip();

            _scroll.DrawScrollbar(viewport, contentHeight);
        }

        private string CategoryKey()
        {
            var name = _sidebar.Selected.ToString();
            return char.ToLowerInvariant(name[0]) + name.Substring(1);
        }
    }
}
