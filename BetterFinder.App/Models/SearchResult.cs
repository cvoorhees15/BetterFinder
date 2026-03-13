using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App.Models;

public sealed class SearchResult
{
    public required string Name { get; init; }
    public required string FullPath { get; init; }
    public required bool IsDirectory { get; init; }
    public DateTime LastModifiedUtc { get; init; }
    public long? SizeBytes { get; init; }
    public string? MatchContext { get; init; }
    public int? MatchLineNumber { get; init; }

    public bool HasMatchContext => !string.IsNullOrEmpty(MatchContext);

    public FontAwesomeSolidIcons Icon => FileIconMapper.GetIcon(Name, IsDirectory);

    public string Details
    {
        get
        {
            if (IsDirectory)
            {
                return LastModifiedUtc.ToLocalTime().ToString("g");
            }

            var sizeText = SizeBytes is null ? "-" : FormatSize(SizeBytes.Value);
            return $"{sizeText} • {LastModifiedUtc.ToLocalTime():g}";
        }
    }

    private static string FormatSize(long size)
    {
        string[] suffixes = ["B", "KB", "MB", "GB", "TB"];
        var value = (double)size;
        var suffixIndex = 0;

        while (value >= 1024 && suffixIndex < suffixes.Length - 1)
        {
            value /= 1024;
            suffixIndex++;
        }

        return $"{value:0.#} {suffixes[suffixIndex]}";
    }
}
