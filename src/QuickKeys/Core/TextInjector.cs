using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace QuickKeys.Core
{
    /// <summary>
    /// Handles text injection using Windows SendInput API
    /// </summary>
    public class TextInjector
    {
        private const int INJECTION_DELAY_MS = 100;
        private static readonly object _lock = new object();

        // Windows API structures and imports
        [DllImport("user32.dll")]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public INPUTUNION U;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct INPUTUNION
        {
            [FieldOffset(0)]
            public MOUSEINPUT mi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_UNICODE = 0x0004;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        /// <summary>
        /// Injects text into the currently active window using SendInput
        /// </summary>
        public static void InjectText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            // Use lock to prevent simultaneous injections
            lock (_lock)
            {
                // Delay to ensure hotkey is released
                Thread.Sleep(INJECTION_DELAY_MS);

                // Run injection asynchronously to not block
                Task.Run(() =>
                {
                    try
                    {
                        SendInputText(text);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error injecting text: {ex.Message}");
                    }
                });
            }
        }

        /// <summary>
        /// Sends text using Windows SendInput API
        /// </summary>
        private static void SendInputText(string text)
        {
            foreach (char c in text)
            {
                // Create input for key down
                INPUT[] inputs = new INPUT[2];
                
                // Key down
                inputs[0] = new INPUT
                {
                    type = INPUT_KEYBOARD,
                    U = new INPUTUNION
                    {
                        ki = new KEYBDINPUT
                        {
                            wVk = 0,
                            wScan = c,
                            dwFlags = KEYEVENTF_UNICODE,
                            time = 0,
                            dwExtraInfo = IntPtr.Zero
                        }
                    }
                };

                // Key up
                inputs[1] = new INPUT
                {
                    type = INPUT_KEYBOARD,
                    U = new INPUTUNION
                    {
                        ki = new KEYBDINPUT
                        {
                            wVk = 0,
                            wScan = c,
                            dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP,
                            time = 0,
                            dwExtraInfo = IntPtr.Zero
                        }
                    }
                };

                // Send the input
                SendInput(2, inputs, Marshal.SizeOf(typeof(INPUT)));
                
                // Small delay between characters for reliability
                Thread.Sleep(1);
            }
        }

        /// <summary>
        /// Injects text with custom delay
        /// </summary>
        public static void InjectText(string text, int delayMs)
        {
            if (string.IsNullOrEmpty(text))
                return;

            lock (_lock)
            {
                Thread.Sleep(delayMs);
                
                Task.Run(() =>
                {
                    try
                    {
                        SendInputText(text);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error injecting text: {ex.Message}");
                    }
                });
            }
        }
    }
}
