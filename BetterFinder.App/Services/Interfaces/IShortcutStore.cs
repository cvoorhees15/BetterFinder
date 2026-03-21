using BetterFinder.App.Models.Shortcuts;

namespace BetterFinder.App.Services;

/// <summary>
/// Persists user-customized keyboard shortcuts.
/// </summary>
public interface IShortcutStore
{
    IReadOnlyList<ShortcutPreference> LoadShortcuts();

    void SaveShortcuts(IEnumerable<ShortcutPreference> shortcuts);
}
