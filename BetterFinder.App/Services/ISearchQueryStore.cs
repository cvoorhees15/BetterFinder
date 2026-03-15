using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

/// <summary>
/// Provides persistence for the user's saved <see cref="SavedSearch"/> entries.
/// </summary>
public interface ISearchQueryStore
{
    /// <summary>
    /// Loads the persisted list of saved searches.
    /// Returns an empty list if no data has been saved yet or if loading fails.
    /// </summary>
    /// <returns>A read-only list of <see cref="SavedSearch"/> entries.</returns>
    IReadOnlyList<SavedSearch> LoadSearches();

    /// <summary>
    /// Persists the given collection of saved searches, overwriting any previously saved data.
    /// Failures are silently swallowed to avoid disrupting the app.
    /// </summary>
    /// <param name="searches">The saved searches to persist.</param>
    void SaveSearches(IEnumerable<SavedSearch> searches);
}
