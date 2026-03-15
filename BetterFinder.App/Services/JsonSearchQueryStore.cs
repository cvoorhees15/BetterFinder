using System.Text.Json;
using BetterFinder.App.Models;

namespace BetterFinder.App.Services;

/// <summary>
/// Implements <see cref="ISearchQueryStore"/> by serializing saved searches to and from
/// a JSON file (<c>searches.json</c>) stored in the MAUI app data directory.
/// </summary>
public sealed class JsonSearchQueryStore : ISearchQueryStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _searchesFilePath = Path.Combine(FileSystem.AppDataDirectory, "searches.json");

    /// <summary>
    /// Reads and deserializes the saved-searches JSON file.
    /// Returns an empty list if the file is absent, empty, or cannot be parsed.
    /// </summary>
    /// <returns>A read-only list of <see cref="SavedSearch"/> entries.</returns>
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

    /// <summary>
    /// Serializes <paramref name="searches"/> to the JSON file, creating the directory
    /// if it does not already exist. Failures are silently swallowed.
    /// </summary>
    /// <param name="searches">The saved searches to persist.</param>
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
