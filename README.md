
# QuickKeys

  

A lightweight Windows system tray application for customizable keyboard macros and text expansion.

  

![QuickKeys Icon](src/QuickKeys/Resources/icon.ico)

  

## Features

  

✨ **Custom Hotkeys** - Configure any key combination (F1-F12, Ctrl+A, Alt+Q, Numpad keys, etc.)
🗂️ **4 Macro Maps** - Switch between 4 independent macro sets with 11 slots each (44 total macros)
⚡ **Instant Text Injection** - Fast, reliable text insertion using Windows SendInput API
🎯 **Hotkey Capture** - Press keys to capture combinations instead of typing them manually
💾 **Persistent Storage** - Macros saved as JSON in `%LocalAppData%\QuickKeys\`
🪟 **System Tray Integration** - Runs quietly in background with context menu
🎨 **Clean UI** - Modern settings dialog with tabbed interface

  

## Installation

  

### Prerequisites

  

- Windows 10/11

- .NET 9.0 Runtime ([Download](https://dotnet.microsoft.com/download/dotnet/9.0))

  

### Quick Start

  

1. Download the latest release from [Releases](https://github.com/adorableAppa/QuickKeys/releases)
2. Extract `QuickKeys.exe` and `icon.ico` to a folder
3. Run `QuickKeys.exe`
4. Right-click the tray icon → **Settings** to configure macros

  

## Usage

  

### Basic Setup

  

1.  **Open Settings**: Right-click tray icon → Settings
2.  **Configure Macro**:
- Click "Capture" button next to empty slot
- Press desired key combination (e.g., `Ctrl+Q`)
- Enter text to insert
- Click "Save"
3.  **Use Macro**: Press configured hotkey anywhere on Windows

  

### Switching Maps

  
- Right-click tray icon → Switch to Map 1/2/3/4
- Each map has 11 independent macro slots
- Current map shown in tray icon tooltip

  

### Hotkey Examples

  

-  `F1` - Function keys
-  `Ctrl+A` - Modifier combinations
-  `Alt+Shift+Q` - Multiple modifiers
-  `Num7` - Numpad keys (distinct from regular numbers)
-  `Ctrl+Num5` - Numpad with modifiers

  

## Building from Source

  

### Prerequisites

  

- .NET 9.0 SDK ([Download](https://dotnet.microsoft.com/download/dotnet/9.0))
- Windows 10/11
- PowerShell or Command Prompt

  

# Build Steps

  

### Clone repository

`git clone https://github.com/yourusername/QuickKeys.git`
`cd QuickKeys`

### Build Debug version
`cd src/QuickKeys`
`dotnet build`

### Run
`dotnet run`

 ### Or build Release
`dotnet build -c Release`

### Output Location

  

- Debug: `src/QuickKeys/bin/Debug/net9.0-windows/QuickKeys.exe`
- Release: `src/QuickKeys/bin/Release/net9.0-windows/QuickKeys.exe`

  

## Project Structure

  

```

QuickKeys/
├── src/
│ └── QuickKeys/
│ ├── Core/ # Core logic
│ │ ├── HotkeyManager.cs # Global hotkey registration
│ │ ├── HotkeyHelper.cs # Hotkey parsing utilities
│ │ ├── MacroMap.cs # Macro storage & management
│ │ └── TextInjector.cs # Text injection via SendInput
│ ├── Models/ # Data models
│ │ └── MacroEntry.cs # Macro data structure
│ ├── Services/ # Services
│ │ ├── TrayIconService.cs # System tray integration
│ │ └── ConfigManager.cs # JSON config persistence
│ ├── Forms/ # UI Forms
│ │ └── SettingsForm.cs # Settings window
│ ├── Resources/ # Assets
│ │ └── icon.ico # Application icon
│ ├── Program.cs # Entry point
│ ├── QuickKeysContext.cs # Application context
│ └── QuickKeys.csproj # Project file
├── QuickKeys.sln # Solution file
└── README.md # This file

```

  

## Configuration

  

### Config File Location

  

`%LocalAppData%\QuickKeys\quickkeys_config.json`

  

### Config Format

  

```
[
  {
    "MapId": 1,
    "MapName": "Map 1",
    "Macros": {
      "Num7": {
        "Key": "Num1",
        "Text": "Hello World!",
        "IsEnabled": true,
        "VirtualKeyCode": 103,
        "Modifiers": 0
      }
    }
  },
  {
    "MapId": 2,
    "MapName": "Map 2",
    "Macros": {}
  },
  {
    "MapId": 3,
    "MapName": "Map 3",
    "Macros": {}
  },
  {
    "MapId": 4,
    "MapName": "Map 4",
    "Macros": {}
  }
]
```

  

### Manual Editing

  

You can manually edit the JSON file while QuickKeys is **not running**. Restart the app to load changes.

  

## Troubleshooting

  

### Hotkeys Not Working
- Check if another application is using the same hotkey
- Try a different key combination
- Restart QuickKeys

  

### Icon Not Showing
- Ensure `icon.ico` is in the same folder as `QuickKeys.exe`
- Check Windows system tray settings (Show all icons)

  

### Config Not Saving
- Ensure write permissions to `%LocalAppData%\QuickKeys\`
- Check for disk space
- Run as administrator if needed

  

## Contributing

Contributions welcome! Please:
1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

  

## License

  

MIT License - See LICENSE file for details

  

## Acknowledgments

  

- Built with .NET 9.0 and Windows Forms
- Uses Windows API for global hotkey registration
- SendInput API for reliable text injection

  

## Author

  

Eric - [GitHub Profile](https://github.com/adorableAppa)

  

---

  

**⭐ Star this repo if you find it useful!**
