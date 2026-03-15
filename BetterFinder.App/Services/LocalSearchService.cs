using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

/// <summary>
/// Implements <see cref="ISearchService"/> by scanning the local file system recursively.
/// Supports two modes: file-name matching and file-content (text) matching.
/// Results are streamed incrementally and capped at <see cref="MaxResults"/> to keep
/// the UI responsive on large directory trees.
/// </summary>
public sealed class LocalSearchService : ISearchService
{
    /// <summary>Maximum number of results returned per search to avoid overwhelming the UI.</summary>
    private const int MaxResults = 200;

    /// <summary>Files larger than this threshold are skipped during content search.</summary>
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    /// <summary>Number of bytes read from the start of a file to detect binary content.</summary>
    private const int BinaryCheckBytes = 8192; // 8 KB

    /// <summary>
    /// Searches the directory tree at <paramref name="rootPath"/> for entries matching
    /// <paramref name="query"/> using the specified <paramref name="mode"/>, yielding
    /// results as they are found.
    /// </summary>
    /// <param name="rootPath">The root directory to search recursively.</param>
    /// <param name="query">The case-insensitive search term.</param>
    /// <param name="mode">
    /// <see cref="SearchMode.FileName"/> to match file/folder names;
    /// <see cref="SearchMode.FileContent"/> to match text inside files.
    /// </param>
    /// <param name="ct">Cancellation token; throwing <see cref="OperationCanceledException"/> on new keystrokes is expected.</param>
    /// <returns>An async stream of matching <see cref="SearchResult"/> objects.</returns>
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

    /// <summary>
    /// Heuristically determines whether a file is binary by reading the first
    /// <see cref="BinaryCheckBytes"/> bytes and checking for null bytes.
    /// Returns <see langword="true"/> (treat as binary) if the file cannot be read.
    /// </summary>
    /// <param name="filePath">The path to the file to inspect.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><see langword="true"/> if the file appears to be binary; otherwise <see langword="false"/>.</returns>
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

    /// <summary>
    /// Builds a <see cref="SearchResult"/> for the given path, distinguishing between
    /// files and directories. Returns <see langword="null"/> if metadata cannot be read.
    /// </summary>
    /// <param name="path">The absolute path to the file or directory.</param>
    /// <returns>A populated <see cref="SearchResult"/>, or <see langword="null"/> on failure.</returns>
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
