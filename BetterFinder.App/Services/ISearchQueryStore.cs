using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

public interface ISearchQueryStore
{
    IReadOnlyList<SavedSearch> LoadSearches();
    void SaveSearches(IEnumerable<SavedSearch> searches);
}
