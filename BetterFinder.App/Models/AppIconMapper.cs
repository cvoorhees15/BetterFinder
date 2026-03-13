using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App.Models;

public static class AppIconMapper
{
    public static FontAwesomeSolidIcons GetFavoriteIcon(string glyph)
        => NormalizeFavoriteGlyph(glyph) switch
        {
            "home" => FontAwesomeSolidIcons.House,
            "tree" or "root" => FontAwesomeSolidIcons.Tree,
            "hard-drive" or "drive" => FontAwesomeSolidIcons.HardDrive,
            "folder-open" => FontAwesomeSolidIcons.FolderOpen,
            _ => FontAwesomeSolidIcons.Folder
        };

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
