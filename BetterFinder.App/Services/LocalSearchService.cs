using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

public sealed class LocalSearchService : ISearchService
{
    private const int MaxResults = 200;
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB
    private const int BinaryCheckBytes = 8192; // 8 KB

    public async IAsyncEnumerable<SearchResult> SearchAsync(
        string rootPath, string query, SearchMode mode,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
    {
        if (!Directory.Exists(rootPath) || string.IsNullOrWhiteSpace(query))
        {
            yield break;
        }

        var count = 0;

        if (mode == SearchMode.FileName)
        {
            IEnumerable<string> entries;
            try
            {
                entries = Directory.EnumerateFileSystemEntries(rootPath, "*", SearchOption.AllDirectories);
            }
            catch
            {
                yield break;
            }

            foreach (var entryPath in entries)
            {
                ct.ThrowIfCancellationRequested();

                var name = Path.GetFileName(entryPath);
                if (!name.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var result = BuildResult(entryPath);
                if (result is null)
                {
                    continue;
                }

                yield return result;
                count++;

                if (count >= MaxResults)
                {
                    yield break;
                }
            }
        }
        else
        {
            IEnumerable<string> files;
            try
            {
                files = Directory.EnumerateFiles(rootPath, "*", SearchOption.AllDirectories);
            }
            catch
            {
                yield break;
            }

            foreach (var filePath in files)
            {
                ct.ThrowIfCancellationRequested();

                var info = new FileInfo(filePath);
                if (!info.Exists || info.Length > MaxFileSizeBytes)
                {
                    continue;
                }

                if (await IsBinaryFileAsync(filePath, ct))
                {
                    continue;
                }

                SearchResult? match = null;
                try
                {
                    using var reader = new StreamReader(filePath);
                    var lineNumber = 0;

                    string? line;
                    while ((line = await reader.ReadLineAsync(ct)) is not null)
                    {
                        ct.ThrowIfCancellationRequested();
                        lineNumber++;

                        if (!line.Contains(query, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        var baseResult = BuildResult(filePath);
                        if (baseResult is null)
                        {
                            break;
                        }

                        match = new SearchResult
                        {
                            Name = baseResult.Name,
                            FullPath = baseResult.FullPath,
                            IsDirectory = baseResult.IsDirectory,
                            LastModifiedUtc = baseResult.LastModifiedUtc,
                            SizeBytes = baseResult.SizeBytes,
                            MatchContext = line.Trim(),
                            MatchLineNumber = lineNumber
                        };
                        break;
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch
                {
                    continue;
                }

                if (match is null)
                {
                    continue;
                }

                yield return match;
                count++;

                if (count >= MaxResults)
                {
                    yield break;
                }
            }
        }
    }

    private static async Task<bool> IsBinaryFileAsync(string filePath, CancellationToken ct)
    {
        try
        {
            var buffer = new byte[BinaryCheckBytes];
            await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var bytesRead = await stream.ReadAsync(buffer.AsMemory(0, BinaryCheckBytes), ct);

            for (var i = 0; i < bytesRead; i++)
            {
                if (buffer[i] == 0)
                {
                    return true;
                }
            }

            return false;
        }
        catch
        {
            return true;
        }
    }

    private static SearchResult? BuildResult(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                var dir = new DirectoryInfo(path);
                return new SearchResult
                {
                    Name = dir.Name,
                    FullPath = path,
                    IsDirectory = true,
                    LastModifiedUtc = dir.LastWriteTimeUtc,
                    SizeBytes = null
                };
            }

            var info = new FileInfo(path);
            return new SearchResult
            {
                Name = info.Name,
                FullPath = path,
                IsDirectory = false,
                LastModifiedUtc = info.LastWriteTimeUtc,
                SizeBytes = info.Length
            };
        }
        catch
        {
            return null;
        }
    }
}
