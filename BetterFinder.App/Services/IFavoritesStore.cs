using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

public interface IFavoritesStore
{
    IReadOnlyList<FavoriteLocation> LoadFavorites();
    void SaveFavorites(IEnumerable<FavoriteLocation> favorites);
}
