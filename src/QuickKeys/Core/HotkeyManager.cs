using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QuickKeys.Models;

namespace QuickKeys.Core
{
    /// <summary>
    /// Event arguments for hotkey events
    /// </summary>
    public class HotkeyPressedEventArgs : EventArgs
    {
        public int HotkeyId { get; }

        public HotkeyPressedEventArgs(int hotkeyId)
        {
            HotkeyId = hotkeyId;
        }
    }

    /// <summary>
    /// Manages global hotkey registration and processing with custom keys
    /// </summary>
    public class HotkeyManager : IDisposable
    {
        // Windows API Imports
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // Modifier key constants
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint MOD_WIN = 0x0008;

        private readonly IntPtr _handle;
        private bool _disposed = false;
        private Dictionary<int, MacroEntry> _registeredHotkeys;
        private int _nextHotkeyId = 1;

        public event EventHandler<HotkeyPressedEventArgs>? HotkeyPressed;

        public HotkeyManager(IntPtr windowHandle)
        {
            _handle = windowHandle;
            _registeredHotkeys = new Dictionary<int, MacroEntry>();
        }

        /// <summary>
        /// Registers a single hotkey
        /// </summary>
        public bool RegisterHotkey(MacroEntry macro)
        {
            if (macro.VirtualKeyCode == 0)
                return false;

            int hotkeyId = _nextHotkeyId++;
            
            if (RegisterHotKey(_handle, hotkeyId, macro.Modifiers, macro.VirtualKeyCode))
            {
                _registeredHotkeys[hotkeyId] = macro;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Registers multiple hotkeys
        /// </summary>
        public void RegisterHotkeys(List<MacroEntry> macros)
        {
            foreach (var macro in macros)
            {
                if (macro.IsEnabled && !string.IsNullOrEmpty(macro.Text))
                {
                    RegisterHotkey(macro);
                }
            }
        }

        /// <summary>
        /// Unregisters all hotkeys
        /// </summary>
        public void UnregisterAllHotkeys()
        {
            foreach (var id in _registeredHotkeys.Keys)
            {
                UnregisterHotKey(_handle, id);
            }
            _registeredHotkeys.Clear();
            _nextHotkeyId = 1;
        }

        /// <summary>
        /// Reloads all hotkeys (unregister old, register new)
        /// </summary>
        public void ReloadHotkeys(List<MacroEntry> macros)
        {
            UnregisterAllHotkeys();
            RegisterHotkeys(macros);
        }

        /// <summary>
        /// Processes Windows messages (WM_HOTKEY)
        /// </summary>
        public void ProcessHotkey(Message m)
        {
            const int WM_HOTKEY = 0x0312;

            if (m.Msg == WM_HOTKEY)
            {
                int hotkeyId = m.WParam.ToInt32();
                
                // Trigger event with the hotkey ID
                HotkeyPressed?.Invoke(this, new HotkeyPressedEventArgs(hotkeyId));
            }
        }

        /// <summary>
        /// Gets the macro associated with a hotkey ID
        /// </summary>
        public MacroEntry? GetMacro(int hotkeyId)
        {
            return _registeredHotkeys.ContainsKey(hotkeyId) ? _registeredHotkeys[hotkeyId] : null;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                UnregisterAllHotkeys();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
