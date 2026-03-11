using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

public interface ISearchService
{
    IAsyncEnumerable<SearchResult> SearchAsync(
        string rootPath, string query, SearchMode mode, CancellationToken ct);
}
