using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App.Models;

/// <summary>
/// Represents a single result returned by a search operation.
/// Extends the basic file-system entry information with optional match context
/// (a snippet of matching text and the line number where it was found).
/// </summary>
public sealed class SearchResult
{
    /// <summary>Gets the file or directory name (without the parent path).</summary>
    public required string Name { get; init; }

    /// <summary>Gets the absolute path to this entry.</summary>
    public required string FullPath { get; init; }

    /// <summary>Gets a value indicating whether this result is a directory rather than a file.</summary>
    public required bool IsDirectory { get; init; }

    /// <summary>Gets the UTC timestamp of the last write to this entry.</summary>
    public DateTime LastModifiedUtc { get; init; }

    /// <summary>
    /// Gets the file size in bytes, or <see langword="null"/> for directories.
    /// </summary>
    public long? SizeBytes { get; init; }

    /// <summary>
    /// Gets the trimmed line of text from the file that contained the query match,
    /// or <see langword="null"/> for file-name search results.
    /// </summary>
    public string? MatchContext { get; init; }

    /// <summary>
    /// Gets the 1-based line number within the file where <see cref="MatchContext"/> was found,
    /// or <see langword="null"/> for file-name search results.
    /// </summary>
    public int? MatchLineNumber { get; init; }

    /// <summary>
    /// Gets a value indicating whether this result includes inline match context text
    /// (i.e. it came from a file-content search).
    /// </summary>
    public bool HasMatchContext => !string.IsNullOrEmpty(MatchContext);

    /// <summary>
    /// Gets the FontAwesome icon appropriate for this result's file type or folder name.
    /// Resolved by <see cref="FileIconMapper.GetIcon"/>.
    /// </summary>
    public FontAwesomeSolidIcons Icon => FileIconMapper.GetIcon(Name, IsDirectory);

    /// <summary>
    /// Gets a human-readable summary string displayed in the detail column.
    /// Directories show only the last-modified date; files show size and date.
    /// </summary>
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

    /// <summary>
    /// Formats a raw byte count into a human-readable string with the most
    /// appropriate unit suffix (B, KB, MB, GB, or TB).
    /// </summary>
    /// <param name="size">The file size in bytes.</param>
    /// <returns>A formatted size string such as "4.2 MB".</returns>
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
