using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuickKeys.Core;
using QuickKeys.Models;
using QuickKeys.Services;
using QuickKeys.Forms;

namespace QuickKeys
{
    /// <summary>
    /// Main application context that runs in the system tray
    /// </summary>
    public class QuickKeysContext : ApplicationContext
    {
        private HotkeyManager? _hotkeyManager;
        private MacroMapManager _mapManager = null!;
        private TrayIconService _trayService = null!;
        private ConfigManager _configManager = null!;
        private MessageWindow _messageWindow = null!;
        private SettingsForm? _settingsForm;

        public QuickKeysContext()
        {
            // Initialize managers
            _mapManager = new MacroMapManager();
            _configManager = new ConfigManager();
            
            // Load saved configuration
            try
            {
                _configManager.LoadMaps(_mapManager);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load configuration:\n{ex.Message}\n\nUsing default settings.", 
                    "QuickKeys", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
            // Create hidden message window for hotkey messages
            _messageWindow = new MessageWindow();
            _messageWindow.MessageReceived += OnMessageReceived;

            // Initialize hotkey manager
            _hotkeyManager = new HotkeyManager(_messageWindow.Handle);
            _hotkeyManager.HotkeyPressed += OnHotkeyPressed;
            
            // Register hotkeys from all maps
            RegisterAllMapHotkeys();

            // Initialize tray icon
            _trayService = new TrayIconService(_mapManager);
            _trayService.SettingsRequested += OnSettingsRequested;
            _trayService.ExitRequested += OnExitRequested;

            // Show startup notification
            _trayService.ShowNotification("QuickKeys started successfully!");
        }

        /// <summary>
        /// Registers hotkeys from all maps
        /// </summary>
        private void RegisterAllMapHotkeys()
        {
            var allMacros = new List<MacroEntry>();
            
            foreach (var map in _mapManager.Maps)
            {
                allMacros.AddRange(map.GetAllMacros());
            }

            _hotkeyManager?.RegisterHotkeys(allMacros);
        }

        /// <summary>
        /// Handles hotkey press events
        /// </summary>
        private void OnHotkeyPressed(object? sender, HotkeyPressedEventArgs e)
        {
            var macro = _hotkeyManager?.GetMacro(e.HotkeyId);
            
            if (macro != null && macro.IsEnabled && !string.IsNullOrEmpty(macro.Text))
            {
                TextInjector.InjectText(macro.Text);
            }
        }

        /// <summary>
        /// Receives Windows messages
        /// </summary>
        private void OnMessageReceived(Message m)
        {
            _hotkeyManager?.ProcessHotkey(m);
        }

        /// <summary>
        /// Opens settings window
        /// </summary>
        private void OnSettingsRequested(object? sender, EventArgs e)
        {
            // Prevent multiple settings windows
            if (_settingsForm != null && !_settingsForm.IsDisposed)
            {
                _settingsForm.BringToFront();
                _settingsForm.Activate();
                return;
            }

            // Create and show settings form
            _settingsForm = new SettingsForm(_mapManager, _configManager);
            _settingsForm.FormClosed += (s, args) =>
            {
                _settingsForm = null;
                
                // Reload hotkeys after settings are closed
                _hotkeyManager?.UnregisterAllHotkeys();
                RegisterAllMapHotkeys();
            };
            _settingsForm.Show();
        }

        /// <summary>
        /// Exits the application
        /// </summary>
        private void OnExitRequested(object? sender, EventArgs e)
        {
            _hotkeyManager?.Dispose();
            _trayService?.Dispose();
            _messageWindow?.Close();
            Application.Exit();
        }

        /// <summary>
        /// Hidden window to receive Windows messages
        /// </summary>
        private class MessageWindow : Form
        {
            public event Action<Message>? MessageReceived;

            public MessageWindow()
            {
                // Make the window invisible
                this.FormBorderStyle = FormBorderStyle.None;
                this.ShowInTaskbar = false;
                this.WindowState = FormWindowState.Minimized;
                this.Opacity = 0;
            }

            protected override void WndProc(ref Message m)
            {
                MessageReceived?.Invoke(m);
                base.WndProc(ref m);
            }
        }
    }
}
