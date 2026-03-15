namespace BetterFinder.App.Models;

/// <summary>
/// Represents a single segment in the navigation breadcrumb trail,
/// pairing the display label for a path component with its absolute path.
/// </summary>
public sealed class BreadcrumbSegment
{
    /// <summary>Gets the display name shown in the breadcrumb (e.g. "Documents").</summary>
    public required string Name { get; init; }

    /// <summary>Gets the absolute file-system path this segment navigates to when selected.</summary>
    public required string FullPath { get; init; }
}
