using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

/// <summary>
/// Provides persistence for the user's pinned <see cref="FavoriteLocation"/> entries.
/// </summary>
public interface IFavoritesStore
{
    /// <summary>
    /// Loads the persisted list of favorites.
    /// Returns an empty list if no data has been saved yet or if loading fails.
    /// </summary>
    /// <returns>A read-only list of <see cref="FavoriteLocation"/> entries.</returns>
    IReadOnlyList<FavoriteLocation> LoadFavorites();

    /// <summary>
    /// Persists the given collection of favorites, overwriting any previously saved data.
    /// Failures are silently swallowed to avoid disrupting navigation.
    /// </summary>
    /// <param name="favorites">The favorites to persist.</param>
    void SaveFavorites(IEnumerable<FavoriteLocation> favorites);
}
