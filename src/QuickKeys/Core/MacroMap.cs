using System.Collections.Generic;
using System.Linq;
using QuickKeys.Models;

namespace QuickKeys.Core
{
    /// <summary>
    /// Manages the 4 macro maps with 11 macros each (F1-F11)
    /// </summary>
    public class MacroMap
    {
        public int MapId { get; set; }
        public string MapName { get; set; }
        public Dictionary<string, MacroEntry> Macros { get; set; }

        public MacroMap(int mapId, string mapName)
        {
            MapId = mapId;
            MapName = mapName;
            Macros = new Dictionary<string, MacroEntry>();
        }

        // Constructor for JSON deserialization (Map name only)
        public MacroMap(string mapName)
        {
            MapId = 0;
            MapName = mapName;
            Macros = new Dictionary<string, MacroEntry>();
        }

        /// <summary>
        /// Gets a macro by key name (e.g., "F1")
        /// </summary>
        public MacroEntry? GetMacro(string key)
        {
            return Macros.ContainsKey(key) ? Macros[key] : null;
        }

        /// <summary>
        /// Sets or updates a macro
        /// </summary>
        public void SetMacro(string key, string text, bool isEnabled = true)
        {
            if (Macros.ContainsKey(key))
            {
                Macros[key].Text = text;
                Macros[key].IsEnabled = isEnabled;
            }
            else
            {
                Macros[key] = new MacroEntry(key, text) { IsEnabled = isEnabled };
            }
        }

        /// <summary>
        /// Gets all macros as a list
        /// </summary>
        public List<MacroEntry> GetAllMacros()
        {
            return Macros.Values.ToList();
        }

        /// <summary>
        /// Clears all macros
        /// </summary>
        public void ClearAll()
        {
            Macros.Clear();
        }
    }

    /// <summary>
    /// Manages all 4 macro maps
    /// </summary>
    public class MacroMapManager
    {
        public List<MacroMap> Maps { get; set; }
        public int CurrentMapIndex { get; set; }

        public MacroMapManager()
        {
            Maps = new List<MacroMap>();
            InitializeMaps();
            CurrentMapIndex = 0;
        }

        /// <summary>
        /// Initializes 4 default maps
        /// </summary>
        private void InitializeMaps()
        {
            for (int i = 0; i < 4; i++)
            {
                Maps.Add(new MacroMap(i + 1, $"Map {i + 1}"));
            }
        }

        /// <summary>
        /// Gets the currently active map
        /// </summary>
        public MacroMap GetCurrentMap()
        {
            return Maps[CurrentMapIndex];
        }

        /// <summary>
        /// Sets the current map by index (0-3)
        /// </summary>
        public void SetCurrentMap(int mapIndex)
        {
            if (mapIndex >= 0 && mapIndex < Maps.Count)
            {
                CurrentMapIndex = mapIndex;
            }
        }

        /// <summary>
        /// Gets the current map index (0-3)
        /// </summary>
        public int GetCurrentMapIndex()
        {
            return CurrentMapIndex;
        }

        /// <summary>
        /// Switches to the next map (circular)
        /// </summary>
        public void SwitchToNextMap()
        {
            CurrentMapIndex = (CurrentMapIndex + 1) % 4;
        }

        /// <summary>
        /// Switches to a specific map by index (0-3)
        /// </summary>
        public void SwitchToMap(int index)
        {
            if (index >= 0 && index < 4)
            {
                CurrentMapIndex = index;
            }
        }

        /// <summary>
        /// Gets a macro from the current map
        /// </summary>
        public MacroEntry? GetMacroFromCurrentMap(string key)
        {
            return GetCurrentMap().GetMacro(key);
        }
    }
}
