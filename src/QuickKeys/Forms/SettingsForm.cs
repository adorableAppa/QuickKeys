using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuickKeys.Core;
using QuickKeys.Services;
using QuickKeys.Models;

namespace QuickKeys.Forms
{
    public class SettingsForm : Form
    {
        private MacroMapManager _mapManager;
        private ConfigManager _configManager;
        private TabControl _tabControl = null!;
        private Button _saveButton = null!;
        private Button _cancelButton = null!;
        private Label _statusLabel = null!;
        private const int MACROS_PER_MAP = 11;

        public SettingsForm(MacroMapManager mapManager, ConfigManager configManager)
        {
            _mapManager = mapManager;
            _configManager = configManager;
            InitializeComponents();
            LoadCurrentMacros();
        }

        private void InitializeComponents()
        {
            this.Text = "QuickKeys Settings";
            this.Size = new Size(900, 610);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            _tabControl = new TabControl
            {
                Location = new Point(10, 10),
                Size = new Size(860, 460)
            };

            for (int i = 0; i < 4; i++)
                _tabControl.TabPages.Add(CreateMapTab(i));

            _statusLabel = new Label
            {
                Location = new Point(10, 400),
                Size = new Size(700, 20),
                Text = "Tip: Click 'Capture' button and press your hotkey combination",
                ForeColor = Color.Gray
            };

            _saveButton = new Button
            {
                Text = "Save",
                Location = new Point(650, 520),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _saveButton.Click += SaveButton_Click;

            _cancelButton = new Button
            {
                Text = "Cancel",
                Location = new Point(760, 520),
                Size = new Size(90, 35),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[] { _tabControl, _statusLabel, _saveButton, _cancelButton });
        }

        private TabPage CreateMapTab(int mapIndex)
        {
            TabPage tab = new TabPage($"Map {mapIndex + 1}");
            Panel panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            Label headerHotkey = new Label
            {
                Text = "Hotkey",
                Location = new Point(10, 5),
                Size = new Size(120, 20),
                Font = new Font(this.Font, FontStyle.Bold)
            };

            Label headerText = new Label
            {
                Text = "Text to Insert",
                Location = new Point(205, 5),
                Size = new Size(600, 20),
                Font = new Font(this.Font, FontStyle.Bold)
            };

            panel.Controls.Add(headerHotkey);
            panel.Controls.Add(headerText);

            for (int i = 0; i < MACROS_PER_MAP; i++)
                CreateMacroSlot(panel, mapIndex, i);

            tab.Controls.Add(panel);
            return tab;
        }

        private void CreateMacroSlot(Panel panel, int mapIndex, int slotIndex)
        {
            int yPos = 30 + slotIndex * 35;

            // Make hotkey box smaller and non-editable
            TextBox hotkeyBox = new TextBox
            {
                Name = $"Map{mapIndex}_Hotkey{slotIndex}",
                Location = new Point(10, yPos),
                Size = new Size(90, 25),
                ReadOnly = true,
                TabStop = false,  // Can't tab into it
                BackColor = SystemColors.Control,  // Gray background
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center,
                Font = new Font(this.Font.FontFamily, 9F, FontStyle.Regular),
                Cursor = Cursors.Arrow  // No text cursor
            };

            Button captureBtn = new Button
            {
                Location = new Point(105, yPos),
                Size = new Size(90, 25),
                Text = "Capture",
                Tag = hotkeyBox,
                FlatStyle = FlatStyle.System
            };
            captureBtn.Click += (s, e) => {
                var form = new HotkeyCaptureForm();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    hotkeyBox.Text = form.CapturedHotkey;
                }
            };

            TextBox textBox = new TextBox
            {
                Name = $"Map{mapIndex}_Text{slotIndex}",
                Location = new Point(205, yPos),
                Size = new Size(620, 25),
                PlaceholderText = "Enter text to insert..."
            };

            panel.Controls.AddRange(new Control[] { hotkeyBox, captureBtn, textBox });
        }

        private void LoadCurrentMacros()
        {
            for (int mapIndex = 0; mapIndex < 4; mapIndex++)
            {
                // Get all macros and sort them properly
                var allMacros = _mapManager.Maps[mapIndex].GetAllMacros()
                    .OrderBy(m => GetSortOrder(m.Key))  // Custom sort
                    .Take(MACROS_PER_MAP)
                    .ToList();

                Panel? panel = (_tabControl.TabPages[mapIndex].Controls[0] as Panel);
                
                for (int i = 0; i < allMacros.Count; i++)
                {
                    var macro = allMacros[i];
                    
                    var hotkeyBox = panel?.Controls.Find($"Map{mapIndex}_Hotkey{i}", false).FirstOrDefault() as TextBox;
                    var textBox = panel?.Controls.Find($"Map{mapIndex}_Text{i}", false).FirstOrDefault() as TextBox;
                    
                    if (hotkeyBox != null && !string.IsNullOrEmpty(macro.Key))
                    {
                        hotkeyBox.Text = macro.Key;
                    }

                    if (textBox != null)
                    {
                        textBox.Text = macro.Text;
                    }
                }
            }
        }

        /// <summary>
        /// Custom sort order for hotkeys (F1, F2, ... F11, then others)
        /// </summary>
        private int GetSortOrder(string key)
        {
            if (string.IsNullOrEmpty(key))
                return 9999;

            // Extract F-key number if it's an F-key
            if (key.StartsWith("F") && key.Length >= 2)
            {
                string numPart = key.Substring(1).Split('+')[0].Split('-')[0];
                if (int.TryParse(numPart, out int fNum))
                {
                    return fNum; // F1=1, F2=2, ... F11=11
                }
            }

            // Everything else sorted alphabetically after F-keys
            return 1000 + key.GetHashCode() % 1000;
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            try
            {
                for (int mapIndex = 0; mapIndex < 4; mapIndex++)
                {
                    _mapManager.Maps[mapIndex].ClearAll();
                    Panel? panel = (_tabControl.TabPages[mapIndex].Controls[0] as Panel);

                    for (int i = 0; i < MACROS_PER_MAP; i++)
                    {
                        var hotkeyBox = panel?.Controls.Find($"Map{mapIndex}_Hotkey{i}", false).FirstOrDefault() as TextBox;
                        var textBox = panel?.Controls.Find($"Map{mapIndex}_Text{i}", false).FirstOrDefault() as TextBox;

                        string hotkey = hotkeyBox?.Text?.Trim() ?? "";
                        string text = textBox?.Text?.Trim() ?? "";

                        if (!string.IsNullOrEmpty(hotkey) && !string.IsNullOrEmpty(text))
                        {
                            var macro = new MacroEntry { Text = text, IsEnabled = true };
                            HotkeyHelper.ApplyHotkeyToMacro(macro, hotkey);
                            
                            if (macro.VirtualKeyCode != 0)
                            {
                                _mapManager.Maps[mapIndex].SetMacro(hotkey, text, true);
                                var m = _mapManager.Maps[mapIndex].GetMacro(hotkey);
                                if (m != null)
                                {
                                    m.VirtualKeyCode = macro.VirtualKeyCode;
                                    m.Modifiers = macro.Modifiers;
                                }
                            }
                        }
                    }
                }

                _configManager.SaveMaps(_mapManager);
                MessageBox.Show("Settings saved successfully!\n\nHotkeys will be reloaded.", "QuickKeys", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "QuickKeys Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class HotkeyCaptureForm : Form
    {
        public string CapturedHotkey { get; private set; } = "";
        private bool _keyPressed;

        public HotkeyCaptureForm()
        {
            this.Text = "Capture Hotkey";
            this.Size = new Size(400, 150);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.KeyPreview = true;

            var label = new Label
            {
                Text = "Press any key combination...\n\nExamples: F1, Ctrl+A, Alt+Shift+Q\n\nPress ESC to cancel",
                Location = new Point(20, 30),
                Size = new Size(350, 80),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(label);
            this.KeyDown += OnKeyDown;
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (_keyPressed) return;
            _keyPressed = true;

            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            string hotkey = "";
            if (e.Control) hotkey += "Ctrl+";
            if (e.Alt) hotkey += "Alt+";
            if (e.Shift) hotkey += "Shift+";

            string key = GetKeyName(e.KeyCode);
            if (!string.IsNullOrEmpty(key))
            {
                CapturedHotkey = hotkey + key;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                _keyPressed = false;
            }
        }

        private string GetKeyName(Keys k)
        {
            if (k >= Keys.F1 && k <= Keys.F24) return $"F{(int)k - (int)Keys.F1 + 1}";
            if (k >= Keys.A && k <= Keys.Z) return k.ToString();
            if (k >= Keys.D0 && k <= Keys.D9) return k.ToString().Replace("D", "");
            if (k >= Keys.NumPad0 && k <= Keys.NumPad9) return $"Num{(int)k - (int)Keys.NumPad0}";
            
            return k switch
            {
                Keys.Space => "Space",
                Keys.Enter => "Enter",
                Keys.Tab => "Tab",
                Keys.Back => "Backspace",
                Keys.Delete => "Delete",
                Keys.Insert => "Insert",
                Keys.Home => "Home",
                Keys.End => "End",
                Keys.PageUp => "PageUp",
                Keys.PageDown => "PageDown",
                Keys.Left => "Left",
                Keys.Up => "Up",
                Keys.Right => "Right",
                Keys.Down => "Down",
                Keys.OemMinus => "-",
                Keys.Oemplus => "=",
                Keys.OemOpenBrackets => "[",
                Keys.OemCloseBrackets => "]",
                _ => ""
            };
        }
    }
}
