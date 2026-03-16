using System.ComponentModel;
using System.Runtime.CompilerServices;
using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App.Models;

/// <summary>
/// Represents a single file or directory entry in the main directory listing view.
/// </summary>
public sealed class FileSystemEntry : INotifyPropertyChanged
{
    private bool _isHovered;
    private bool _isSelected;

    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Gets the file or directory name (without the parent path).</summary>
    public required string Name { get; init; }

    /// <summary>Gets the absolute path to this entry.</summary>
    public required string FullPath { get; init; }

    /// <summary>Gets a value indicating whether this entry is a directory rather than a file.</summary>
    public required bool IsDirectory { get; init; }

    /// <summary>Gets the UTC timestamp of the last write to this entry.</summary>
    public DateTime LastModifiedUtc { get; init; }

    /// <summary>
    /// Gets the file size in bytes, or <see langword="null"/> for directories
    /// (where size is not tracked).
    /// </summary>
    public long? SizeBytes { get; init; }

    /// <summary>
    /// Gets the FontAwesome icon appropriate for this entry's file type or folder name.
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
    /// Gets or sets a value indicating whether this entry is the active selection in the directory view.
    /// </summary>
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
            {
                return;
            }

            _isSelected = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the pointer is currently hovering this entry.
    /// </summary>
    public bool IsHovered
    {
        get => _isHovered;
        set
        {
            if (_isHovered == value)
            {
                return;
            }

            _isHovered = value;
            OnPropertyChanged();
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

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
