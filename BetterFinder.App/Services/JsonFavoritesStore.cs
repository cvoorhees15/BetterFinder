using System.Text.Json;
using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

public sealed class JsonFavoritesStore : IFavoritesStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _favoritesFilePath = Path.Combine(FileSystem.AppDataDirectory, "favorites.json");

    public IReadOnlyList<FavoriteLocation> LoadFavorites()
    {
        try
        {
            if (!File.Exists(_favoritesFilePath))
            {
                return [];
            }

            var json = File.ReadAllText(_favoritesFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return [];
            }

            return JsonSerializer.Deserialize<List<FavoriteLocation>>(json, SerializerOptions) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public void SaveFavorites(IEnumerable<FavoriteLocation> favorites)
    {
        try
        {
            var directory = Path.GetDirectoryName(_favoritesFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(favorites, SerializerOptions);
            File.WriteAllText(_favoritesFilePath, json);
        }
        catch
        {
            // Ignore persistence failures to keep navigation responsive.
        }
    }
}
