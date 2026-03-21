using System.Text.Json;
using BetterFinder.App.Models.Shortcuts;

namespace BetterFinder.App.Services;

/// <summary>
/// Stores user shortcut bindings in a JSON file inside the app data directory.
/// </summary>
public sealed class JsonShortcutStore : IShortcutStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _shortcutsFilePath = Path.Combine(FileSystem.AppDataDirectory, "shortcuts.json");

    public IReadOnlyList<ShortcutPreference> LoadShortcuts()
    {
        try
        {
            if (!File.Exists(_shortcutsFilePath))
            {
                return [];
            }

            var json = File.ReadAllText(_shortcutsFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return [];
            }

            return JsonSerializer.Deserialize<List<ShortcutPreference>>(json, SerializerOptions) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public void SaveShortcuts(IEnumerable<ShortcutPreference> shortcuts)
    {
        try
        {
            var directory = Path.GetDirectoryName(_shortcutsFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(shortcuts, SerializerOptions);
            File.WriteAllText(_shortcutsFilePath, json);
        }
        catch
        {
            // Ignore persistence failures to keep the app responsive.
        }
    }
}
