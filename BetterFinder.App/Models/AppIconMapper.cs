using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App.Models;

/// <summary>
/// Maps glyph identifiers (keyword strings or emoji) to the appropriate
/// <see cref="FontAwesomeSolidIcons"/> icon for the Favorites sidebar.
/// </summary>
public static class AppIconMapper
{
    /// <summary>
    /// Returns the <see cref="FontAwesomeSolidIcons"/> icon that best represents
    /// the given glyph identifier for a favorite location.
    /// </summary>
    /// <param name="glyph">
    /// A keyword string (e.g. <c>"home"</c>, <c>"hard-drive"</c>) or emoji
    /// (e.g. <c>"🏠"</c>, <c>"💽"</c>) identifying the desired icon.
    /// Unrecognized values fall back to a generic folder icon.
    /// </param>
    /// <returns>The matching <see cref="FontAwesomeSolidIcons"/> value.</returns>
    public static FontAwesomeSolidIcons GetFavoriteIcon(string glyph)
        => NormalizeFavoriteGlyph(glyph) switch
        {
            "home" => FontAwesomeSolidIcons.House,
            "tree" or "root" => FontAwesomeSolidIcons.Tree,
            "hard-drive" or "drive" => FontAwesomeSolidIcons.HardDrive,
            "folder-open" => FontAwesomeSolidIcons.FolderOpen,
            _ => FontAwesomeSolidIcons.Folder
        };

    /// <summary>
    /// Normalizes a glyph string to a lowercase keyword so both emoji and text
    /// identifiers resolve to the same switch arm in <see cref="GetFavoriteIcon"/>.
    /// </summary>
    /// <param name="glyph">The raw glyph string from the model.</param>
    /// <returns>A lowercase keyword string, or the trimmed lowercase input if already a keyword.</returns>
    private static string NormalizeFavoriteGlyph(string glyph)
        => glyph.Trim().ToLowerInvariant() switch
        {
            "🏠" => "home",
            "🌳" => "tree",
            "💽" => "hard-drive",
            "📂" => "folder-open",
            "📁" => "folder",
            var normalized => normalized
        };
}
