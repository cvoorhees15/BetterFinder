namespace BetterFinder.App.Models;

/// <summary>
/// Specifies the criterion used when executing a search.
/// </summary>
public enum SearchMode
{
    /// <summary>Matches entries whose file or folder name contains the query string.</summary>
    FileName,

    /// <summary>Matches files whose text content contains the query string.</summary>
    FileContent
}
