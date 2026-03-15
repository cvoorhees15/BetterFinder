using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

/// <summary>
/// Implements <see cref="IFileSystemService"/> using the local file system APIs
/// provided by the .NET runtime and MAUI's <see cref="FileSystem"/> helper.
/// </summary>
public sealed class LocalFileSystemService : IFileSystemService
{
    /// <summary>
    /// Returns the current user's home directory as the initial navigation path.
    /// Falls back to <see cref="FileSystem.AppDataDirectory"/> if the home directory
    /// cannot be determined.
    /// </summary>
    /// <returns>An absolute path to the starting directory.</returns>
    public string GetInitialDirectory()
    {
        try
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (!string.IsNullOrWhiteSpace(home))
            {
                return home;
            }
        }
        catch
        {
            // Fall back below.
        }

        return FileSystem.AppDataDirectory;
    }

    /// <summary>
    /// Enumerates all directories (sorted A–Z) followed by all files (sorted A–Z) within
    /// <paramref name="path"/>. Unreadable entries are skipped silently.
    /// </summary>
    /// <param name="path">The absolute path of the directory to list.</param>
    /// <returns>
    /// An ordered, read-only list of <see cref="FileSystemEntry"/> objects,
    /// or an empty list if the directory does not exist.
    /// </returns>
    public IReadOnlyList<FileSystemEntry> GetEntries(string path)
    {
        var result = new List<FileSystemEntry>();

        if (!Directory.Exists(path))
        {
            return result;
        }

        try
        {
            var directories = new DirectoryInfo(path)
                .EnumerateDirectories()
                .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
                .Select(d => new FileSystemEntry
                {
                    Name = d.Name,
                    FullPath = d.FullName,
                    IsDirectory = true,
                    LastModifiedUtc = d.LastWriteTimeUtc
                });

            var files = new DirectoryInfo(path)
                .EnumerateFiles()
                .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
                .Select(f => new FileSystemEntry
                {
                    Name = f.Name,
                    FullPath = f.FullName,
                    IsDirectory = false,
                    LastModifiedUtc = f.LastWriteTimeUtc,
                    SizeBytes = f.Length
                });

            result.AddRange(directories);
            result.AddRange(files);
        }
        catch
        {
            // Keep the app responsive if a directory cannot be read.
        }

        return result;
    }

    /// <summary>
    /// Resolves the path to the primary macOS volume by scanning <c>/Volumes</c>
    /// and selecting the first non-data volume (volumes whose names contain "data"
    /// are deprioritized). Returns <paramref name="fallback"/> on non-macOS systems
    /// or when no volume can be found.
    /// </summary>
    /// <param name="fallback">The path to return if no volume can be resolved.</param>
    /// <returns>The resolved volume path, or <paramref name="fallback"/>.</returns>
    public string ResolveDefaultHardDrivePath(string fallback)
    {
        const string volumesPath = "/Volumes";
        try
        {
            if (!Directory.Exists(volumesPath))
            {
                return fallback;
            }

            var volumes = Directory.EnumerateDirectories(volumesPath)
                .Select(Path.GetFileName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .OrderBy(name => name!.Contains("data", StringComparison.OrdinalIgnoreCase))
                .ThenBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (volumes.Count > 0)
            {
                return Path.Combine(volumesPath, volumes[0]!);
            }
        }
        catch
        {
            // Fall through to fallback.
        }

        return fallback;
    }
}
