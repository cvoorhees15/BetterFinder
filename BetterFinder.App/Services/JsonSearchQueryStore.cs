using System.Text.Json;
using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

public sealed class JsonSearchQueryStore : ISearchQueryStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _searchesFilePath = Path.Combine(FileSystem.AppDataDirectory, "searches.json");

    public IReadOnlyList<SavedSearch> LoadSearches()
    {
        try
        {
            if (!File.Exists(_searchesFilePath))
            {
                return [];
            }

            var json = File.ReadAllText(_searchesFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return [];
            }

            return JsonSerializer.Deserialize<List<SavedSearch>>(json, SerializerOptions) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public void SaveSearches(IEnumerable<SavedSearch> searches)
    {
        try
        {
            var directory = Path.GetDirectoryName(_searchesFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(searches, SerializerOptions);
            File.WriteAllText(_searchesFilePath, json);
        }
        catch
        {
            // Ignore persistence failures to keep the app responsive.
        }
    }
}
