using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

/// <summary>
/// Performs asynchronous file-system searches and streams results as they are found.
/// </summary>
public interface ISearchService
{
    /// <summary>
    /// Searches the directory tree rooted at <paramref name="rootPath"/> for entries
    /// that match <paramref name="query"/> according to the specified <paramref name="mode"/>,
    /// yielding results incrementally as they are discovered.
    /// </summary>
    /// <param name="rootPath">The absolute path of the directory to search recursively.</param>
    /// <param name="query">The search string; matching is case-insensitive.</param>
    /// <param name="mode">
    /// Whether to match against file/directory names (<see cref="SearchMode.FileName"/>)
    /// or against file text content (<see cref="SearchMode.FileContent"/>).
    /// </param>
    /// <param name="ct">Token used to cancel an in-progress search.</param>
    /// <returns>An async stream of <see cref="SearchResult"/> objects.</returns>
    IAsyncEnumerable<SearchResult> SearchAsync(
        string rootPath, string query, SearchMode mode, CancellationToken ct);
}
