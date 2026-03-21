namespace BetterFinder.App.Models.Shortcuts;

/// <summary>
/// Persisted user shortcut configuration for a single action.
/// </summary>
public sealed class ShortcutPreference
{
    public string ActionId { get; set; } = string.Empty;

    public string ShortcutText { get; set; } = string.Empty;
}
