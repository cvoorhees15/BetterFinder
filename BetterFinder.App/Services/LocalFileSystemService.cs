using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

public sealed class LocalFileSystemService : IFileSystemService
{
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
}
