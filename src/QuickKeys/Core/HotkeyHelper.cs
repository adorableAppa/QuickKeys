using System;
using System.Windows.Forms;
using QuickKeys.Models;

namespace QuickKeys.Core
{
    /// <summary>
    /// Helper class for converting hotkey strings to virtual key codes
    /// </summary>
    public static class HotkeyHelper
    {
        /// <summary>
        /// Parses a hotkey string (e.g., "Ctrl+A", "F1", "Alt+Shift+Q") into VK code and modifiers
        /// </summary>
        public static bool ParseHotkey(string hotkeyString, out uint vkCode, out uint modifiers)
        {
            vkCode = 0;
            modifiers = 0;

            if (string.IsNullOrWhiteSpace(hotkeyString))
                return false;

            string[] parts = hotkeyString.Split('+');
            
            foreach (string part in parts)
            {
                string trimmed = part.Trim().ToUpper();

                // Check for modifiers
                if (trimmed == "CTRL" || trimmed == "CONTROL")
                {
                    modifiers |= HotkeyManager.MOD_CONTROL;
                }
                else if (trimmed == "ALT")
                {
                    modifiers |= HotkeyManager.MOD_ALT;
                }
                else if (trimmed == "SHIFT")
                {
                    modifiers |= HotkeyManager.MOD_SHIFT;
                }
                else if (trimmed == "WIN" || trimmed == "WINDOWS")
                {
                    modifiers |= HotkeyManager.MOD_WIN;
                }
                else
                {
                    // Try to parse as key
                    vkCode = GetVirtualKeyCode(trimmed);
                }
            }

            return vkCode != 0;
        }

        /// <summary>
        /// Converts a key string to virtual key code
        /// </summary>
        private static uint GetVirtualKeyCode(string key)
        {
            // Function keys
            if (key.StartsWith("F") && key.Length <= 3)
            {
                if (int.TryParse(key.Substring(1), out int fNum) && fNum >= 1 && fNum <= 24)
                {
                    return (uint)(0x70 + fNum - 1); // VK_F1 = 0x70
                }
            }

            // Numpad keys (Num0-Num9)
            if (key.StartsWith("NUM") && key.Length == 4)
            {
                if (int.TryParse(key.Substring(3), out int numpadNum) && numpadNum >= 0 && numpadNum <= 9)
                {
                    return (uint)(0x60 + numpadNum); // VK_NUMPAD0 = 0x60
                }
            }

            // Number keys (top row)
            if (key.Length == 1 && char.IsDigit(key[0]))
            {
                return (uint)key[0]; // '0'-'9' have VK codes 0x30-0x39
            }

            // Letter keys
            if (key.Length == 1 && char.IsLetter(key[0]))
            {
                return (uint)key[0]; // 'A'-'Z' have VK codes 0x41-0x5A
            }

            // Special keys
            switch (key)
            {
                case "SPACE": return 0x20;
                case "ENTER": return 0x0D;
                case "TAB": return 0x09;
                case "ESC": case "ESCAPE": return 0x1B;
                case "BACKSPACE": return 0x08;
                case "DELETE": case "DEL": return 0x2E;
                case "INSERT": case "INS": return 0x2D;
                case "HOME": return 0x24;
                case "END": return 0x23;
                case "PAGEUP": case "PGUP": return 0x21;
                case "PAGEDOWN": case "PGDN": return 0x22;
                case "LEFT": return 0x25;
                case "UP": return 0x26;
                case "RIGHT": return 0x27;
                case "DOWN": return 0x28;
                
                // Punctuation
                case "-": return 0xBD; // OEM_MINUS
                case "=": return 0xBB; // OEM_PLUS
                case "[": return 0xDB; // OEM_4
                case "]": return 0xDD; // OEM_6
                case "\\": return 0xDC; // OEM_5
                case ";": return 0xBA; // OEM_1
                case "'": return 0xDE; // OEM_7
                case ",": return 0xBC; // OEM_COMMA
                case ".": return 0xBE; // OEM_PERIOD
                case "/": return 0xBF; // OEM_2
                
                default: return 0;
            }
        }

        /// <summary>
        /// Applies parsed hotkey info to a MacroEntry
        /// </summary>
        public static void ApplyHotkeyToMacro(MacroEntry macro, string hotkeyString)
        {
            if (ParseHotkey(hotkeyString, out uint vk, out uint mods))
            {
                macro.Key = hotkeyString;
                macro.VirtualKeyCode = vk;
                macro.Modifiers = mods;
            }
        }
    }
}
