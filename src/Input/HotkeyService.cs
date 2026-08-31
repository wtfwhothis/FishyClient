using System;
using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Options;
using UnityEngine.InputSystem;

namespace FishyClient.Input
{
    public sealed class HotkeyService
    {
        private readonly List<Binding> _bindings = new List<Binding>();

        public bool IsCapturing { get; set; }

        public void Register(KeyOption key, Action action)
        {
            _bindings.Add(new Binding(key, action));
        }

        public void Tick()
        {
            if (IsCapturing || GameState.IsTyping)
            {
                return;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            for (var index = 0; index < _bindings.Count; index++)
            {
                var binding = _bindings[index];
                if (binding.Key.Value == Key.None)
                {
                    continue;
                }

                if (keyboard[binding.Key.Value].wasPressedThisFrame)
                {
                    binding.Action();
                }
            }
        }

        public static Key ReadPressedKey()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Key.None;
            }

            foreach (var control in keyboard.allKeys)
            {
                if (control.wasPressedThisFrame)
                {
                    return control.keyCode;
                }
            }

            return Key.None;
        }

        private sealed class Binding
        {
            public Binding(KeyOption key, Action action)
            {
                Key = key;
                Action = action;
            }

            public KeyOption Key { get; }

            public Action Action { get; }
        }
    }
}
