using System.Text.Json;
using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

/// <summary>
/// Implements <see cref="IFavoritesStore"/> by serializing favorites to and from
/// a JSON file (<c>favorites.json</c>) stored in the MAUI app data directory.
/// </summary>
public sealed class JsonFavoritesStore : IFavoritesStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _favoritesFilePath = Path.Combine(FileSystem.AppDataDirectory, "favorites.json");

    /// <summary>
    /// Reads and deserializes the favorites JSON file.
    /// Returns an empty list if the file is absent, empty, or cannot be parsed.
    /// </summary>
    /// <returns>A read-only list of <see cref="FavoriteLocation"/> entries.</returns>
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

    /// <summary>
    /// Serializes <paramref name="favorites"/> to the JSON file, creating the directory
    /// if it does not already exist. Failures are silently swallowed.
    /// </summary>
    /// <param name="favorites">The favorites to persist.</param>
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
