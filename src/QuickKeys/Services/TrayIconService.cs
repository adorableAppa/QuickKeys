using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuickKeys.Core;

namespace QuickKeys.Services
{
    public class TrayIconService : IDisposable
    {
        private NotifyIcon _trayIcon = null!;
        private ContextMenuStrip _contextMenu = null!;
        private MacroMapManager _mapManager;

        public event EventHandler? SettingsRequested;
        public event EventHandler? ExitRequested;

        public TrayIconService(MacroMapManager mapManager)
        {
            _mapManager = mapManager;
            InitializeTrayIcon();
        }

        private void InitializeTrayIcon()
        {
            _contextMenu = new ContextMenuStrip();

            // Map switching menu items
            for (int i = 0; i < 4; i++)
            {
                int mapIndex = i;
                var menuItem = new ToolStripMenuItem($"Switch to Map {i + 1}");
                menuItem.Click += (s, e) => SwitchToMap(mapIndex);
                _contextMenu.Items.Add(menuItem);
            }

            _contextMenu.Items.Add(new ToolStripSeparator());

            // Settings
            var settingsItem = new ToolStripMenuItem("Settings");
            settingsItem.Click += (s, e) => SettingsRequested?.Invoke(this, EventArgs.Empty);
            _contextMenu.Items.Add(settingsItem);

            // Exit
            var exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += (s, e) => ExitRequested?.Invoke(this, EventArgs.Empty);
            _contextMenu.Items.Add(exitItem);

            // Load icon - try multiple paths
            Icon? appIcon = LoadApplicationIcon();

            // Create tray icon
            _trayIcon = new NotifyIcon
            {
                Icon = appIcon ?? SystemIcons.Application,
                Text = "QuickKeys - Map 1",
                Visible = true,
                ContextMenuStrip = _contextMenu
            };

            _trayIcon.DoubleClick += (s, e) => SettingsRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Tries to load the application icon from multiple possible locations
        /// </summary>
        private Icon? LoadApplicationIcon()
        {
            // Try different paths
            string[] possiblePaths = new[]
            {
                "Resources/icon.ico",
                "icon.ico",
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "icon.ico"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icon.ico")
            };

            foreach (string path in possiblePaths)
            {
                try
                {
                    if (File.Exists(path))
                    {
                        return new Icon(path);
                    }
                }
                catch { }
            }

            return null;
        }

        private void SwitchToMap(int mapIndex)
        {
            _mapManager.SetCurrentMap(mapIndex);
            _trayIcon.Text = $"QuickKeys - Map {mapIndex + 1}";
            ShowNotification($"Switched to Map {mapIndex + 1}");
        }

        public void ShowNotification(string message, string title = "QuickKeys")
        {
            _trayIcon.ShowBalloonTip(2000, title, message, ToolTipIcon.Info);
        }

        public void Dispose()
        {
            _trayIcon?.Dispose();
            _contextMenu?.Dispose();
        }
    }
}
