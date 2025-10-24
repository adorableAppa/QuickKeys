namespace QuickKeys.Models
{
    /// <summary>
    /// Represents a single macro with customizable hotkey and text
    /// </summary>
    public class MacroEntry
    {
        /// <summary>
        /// The hotkey (e.g., "F1", "Ctrl+A", "Alt+Q")
        /// </summary>
        public string Key { get; set; }
        
        /// <summary>
        /// The text to be inserted
        /// </summary>
        public string Text { get; set; }
        
        /// <summary>
        /// Is this macro enabled?
        /// </summary>
        public bool IsEnabled { get; set; }
        
        /// <summary>
        /// Virtual Key Code (VK code)
        /// </summary>
        public uint VirtualKeyCode { get; set; }
        
        /// <summary>
        /// Modifier keys (Ctrl, Alt, Shift, Win)
        /// </summary>
        public uint Modifiers { get; set; }
        
        public MacroEntry()
        {
            Key = string.Empty;
            Text = string.Empty;
            IsEnabled = true;
            VirtualKeyCode = 0;
            Modifiers = 0;
        }
        
        public MacroEntry(string key, string text)
        {
            Key = key;
            Text = text;
            IsEnabled = true;
            VirtualKeyCode = 0;
            Modifiers = 0;
        }
    }
}
