using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

/// <summary>
/// Provides file-system operations required by the file explorer,
/// including directory enumeration and platform-specific path resolution.
/// </summary>
public interface IFileSystemService
{
    /// <summary>
    /// Returns the directory the app should open on first launch.
    /// Typically the current user's home directory, with a fallback to the app data directory.
    /// </summary>
    /// <returns>An absolute path to the initial directory.</returns>
    string GetInitialDirectory();

    /// <summary>
    /// Returns an ordered list of <see cref="FileSystemEntry"/> objects for all
    /// directories (alphabetically first) and files within the given path.
    /// Returns an empty list if <paramref name="path"/> does not exist or cannot be read.
    /// </summary>
    /// <param name="path">The absolute path of the directory to enumerate.</param>
    /// <returns>A read-only list of file-system entries sorted by name.</returns>
    IReadOnlyList<FileSystemEntry> GetEntries(string path);

    /// <summary>
    /// Attempts to resolve the path to the primary (non-data) macOS volume under
    /// <c>/Volumes</c>. Returns <paramref name="fallback"/> if no suitable volume is found
    /// or if running on a non-macOS platform.
    /// </summary>
    /// <param name="fallback">The path to return when no volume can be determined.</param>
    /// <returns>The resolved volume path, or <paramref name="fallback"/>.</returns>
    string ResolveDefaultHardDrivePath(string fallback);
}
