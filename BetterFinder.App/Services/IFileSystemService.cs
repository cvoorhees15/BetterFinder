using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

public interface IFileSystemService
{
    string GetInitialDirectory();
    IReadOnlyList<FileSystemEntry> GetEntries(string path);
    string ResolveDefaultHardDrivePath(string fallback);
}
