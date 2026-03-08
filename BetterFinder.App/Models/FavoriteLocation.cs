namespace BetterFinder.App.Models;

public sealed class FavoriteLocation
{
    public required string Name { get; init; }
    public required string FullPath { get; init; }
    public required string Glyph { get; init; }
}
