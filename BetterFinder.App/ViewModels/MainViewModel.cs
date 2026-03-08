using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BetterFinder.App.Models;
using BetterFinder.App.Services;

namespace BetterFinder.App.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly IFileSystemService _fileSystemService;
    private readonly IFavoritesStore _favoritesStore;
    private readonly List<string> _history = [];
    private string _currentPath;
    private string _statusText = string.Empty;
    private FileSystemEntry? _selectedEntry;
    private FavoriteLocation? _selectedFavorite;
    private BreadcrumbSegment? _selectedBreadcrumb;
    private int _historyIndex = -1;

    public MainViewModel(IFileSystemService fileSystemService, IFavoritesStore favoritesStore)
    {
        _fileSystemService = fileSystemService;
        _favoritesStore = favoritesStore;
        _currentPath = string.Empty;

        NavigateCommand = new Command(NavigateToCurrentPath);
        NavigateUpCommand = new Command(NavigateUp);
        NavigateBackCommand = new Command(NavigateBack);
        NavigateForwardCommand = new Command(NavigateForward);
        AddFavoriteCommand = new Command(AddCurrentPathToFavorites);
        RemoveFavoriteCommand = new Command(RemoveCurrentPathFromFavorites);
        OpenSelectedCommand = new Command<FileSystemEntry>(OpenEntry);
        OpenFavoriteCommand = new Command<FavoriteLocation>(OpenFavorite);
        NavigateToBreadcrumbCommand = new Command<BreadcrumbSegment>(NavigateToBreadcrumb);

        Entries = new ObservableCollection<FileSystemEntry>();
        Favorites = new ObservableCollection<FavoriteLocation>();
        Breadcrumbs = new ObservableCollection<BreadcrumbSegment>();
        LoadFavorites();

        try
        {
            _currentPath = _fileSystemService.GetInitialDirectory();
            NavigateToCurrentPath();
        }
        catch (Exception ex)
        {
            StatusText = $"Startup error: {ex.Message}";
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<FileSystemEntry> Entries { get; }
    public ObservableCollection<FavoriteLocation> Favorites { get; }
    public ObservableCollection<BreadcrumbSegment> Breadcrumbs { get; }

    public ICommand NavigateCommand { get; }
    public ICommand NavigateUpCommand { get; }
    public ICommand NavigateBackCommand { get; }
    public ICommand NavigateForwardCommand { get; }
    public ICommand AddFavoriteCommand { get; }
    public ICommand RemoveFavoriteCommand { get; }
    public ICommand OpenSelectedCommand { get; }
    public ICommand OpenFavoriteCommand { get; }
    public ICommand NavigateToBreadcrumbCommand { get; }

    public string CurrentPath
    {
        get => _currentPath;
        set => SetProperty(ref _currentPath, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public bool CanNavigateBack => _historyIndex > 0;

    public bool CanNavigateForward => _historyIndex >= 0 && _historyIndex < _history.Count - 1;

    public bool CanNavigateUp
    {
        get
        {
            try
            {
                return !string.IsNullOrWhiteSpace(CurrentPath) && Directory.GetParent(CurrentPath) is not null;
            }
            catch
            {
                return false;
            }
        }
    }

    public FileSystemEntry? SelectedEntry
    {
        get => _selectedEntry;
        set
        {
            if (SetProperty(ref _selectedEntry, value) && value is not null)
            {
                OpenEntry(value);
                SelectedEntry = null;
            }
        }
    }

    public FavoriteLocation? SelectedFavorite
    {
        get => _selectedFavorite;
        set
        {
            if (SetProperty(ref _selectedFavorite, value) && value is not null)
            {
                OpenFavorite(value);
                SelectedFavorite = null;
            }
        }
    }

    public BreadcrumbSegment? SelectedBreadcrumb
    {
        get => _selectedBreadcrumb;
        set
        {
            if (SetProperty(ref _selectedBreadcrumb, value) && value is not null)
            {
                NavigateToBreadcrumb(value);
                SelectedBreadcrumb = null;
            }
        }
    }

    private void NavigateToCurrentPath()
    {
        if (string.IsNullOrWhiteSpace(CurrentPath) || !Directory.Exists(CurrentPath))
        {
            StatusText = "Directory does not exist.";
            return;
        }

        LoadPath(CurrentPath, true);
    }

    private void NavigateUp()
    {
        try
        {
            var parent = Directory.GetParent(CurrentPath);
            if (parent is not null)
            {
                LoadPath(parent.FullName, true);
            }
        }
        catch
        {
            StatusText = "Unable to navigate to parent directory.";
        }
    }

    private void NavigateBack()
    {
        if (!CanNavigateBack)
        {
            return;
        }

        _historyIndex--;
        LoadPath(_history[_historyIndex], false);
    }

    private void NavigateForward()
    {
        if (!CanNavigateForward)
        {
            return;
        }

        _historyIndex++;
        LoadPath(_history[_historyIndex], false);
    }

    private void OpenFavorite(FavoriteLocation? favorite)
    {
        if (favorite is null)
        {
            return;
        }

        LoadPath(favorite.FullPath, true);
    }

    private void AddCurrentPathToFavorites()
    {
        if (string.IsNullOrWhiteSpace(CurrentPath) || !Directory.Exists(CurrentPath))
        {
            StatusText = "Cannot favorite an invalid path.";
            return;
        }

        var exists = Favorites.Any(f => f.FullPath.Equals(CurrentPath, StringComparison.OrdinalIgnoreCase));
        if (exists)
        {
            StatusText = "Already in favorites.";
            return;
        }

        if (TryGetDefaultFavorite(CurrentPath, out var defaultFavorite))
        {
            Favorites.Add(defaultFavorite);
        }
        else
        {
            Favorites.Add(CreateFavorite(GetDisplayNameForPath(CurrentPath), CurrentPath, "⭐"));
        }

        PersistFavorites();
        StatusText = $"Added to favorites ({Favorites.Count}): {CurrentPath}";
    }

    private void RemoveCurrentPathFromFavorites()
    {
        if (string.IsNullOrWhiteSpace(CurrentPath))
        {
            StatusText = "Cannot remove an invalid path.";
            return;
        }

        var favorite = Favorites.FirstOrDefault(f => f.FullPath.Equals(CurrentPath, StringComparison.OrdinalIgnoreCase));
        if (favorite is null)
        {
            StatusText = "Current path is not in favorites.";
            return;
        }

        Favorites.Remove(favorite);
        PersistFavorites();
        StatusText = $"Removed from favorites ({Favorites.Count}): {CurrentPath}";
    }

    private void NavigateToBreadcrumb(BreadcrumbSegment? breadcrumb)
    {
        if (breadcrumb is null)
        {
            return;
        }

        LoadPath(breadcrumb.FullPath, true);
    }

    private void OpenEntry(FileSystemEntry? entry)
    {
        if (entry is null)
        {
            return;
        }

        if (!entry.IsDirectory)
        {
            StatusText = $"Selected file: {entry.Name}";
            return;
        }

        LoadPath(entry.FullPath, true);
    }

    private void LoadPath(string path, bool addToHistory)
    {
        if (!Directory.Exists(path))
        {
            StatusText = "Directory does not exist.";
            return;
        }

        CurrentPath = path;
        Entries.Clear();
        UpdateBreadcrumbs(path);

        if (addToHistory)
        {
            PushHistory(path);
        }

        var entries = _fileSystemService.GetEntries(path);
        foreach (var entry in entries)
        {
            Entries.Add(entry);
        }

        OnPropertyChanged(nameof(CanNavigateBack));
        OnPropertyChanged(nameof(CanNavigateForward));
        OnPropertyChanged(nameof(CanNavigateUp));
        StatusText = $"{Entries.Count} item(s) in {path}";
    }

    private void PushHistory(string path)
    {
        if (_historyIndex >= 0 && _history[_historyIndex].Equals(path, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (_historyIndex < _history.Count - 1)
        {
            _history.RemoveRange(_historyIndex + 1, _history.Count - _historyIndex - 1);
        }

        _history.Add(path);
        _historyIndex = _history.Count - 1;
    }

    private void UpdateBreadcrumbs(string fullPath)
    {
        Breadcrumbs.Clear();

        var root = Path.GetPathRoot(fullPath);
        if (string.IsNullOrEmpty(root))
        {
            return;
        }

        Breadcrumbs.Add(new BreadcrumbSegment
        {
            Name = string.IsNullOrWhiteSpace(root.TrimEnd(Path.DirectorySeparatorChar))
                ? root
                : root.TrimEnd(Path.DirectorySeparatorChar),
            FullPath = root
        });

        var current = root;
        var remainder = fullPath[root.Length..];
        var segments = remainder.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);

        foreach (var segment in segments)
        {
            current = Path.Combine(current, segment);
            Breadcrumbs.Add(new BreadcrumbSegment
            {
                Name = segment,
                FullPath = current
            });
        }
    }

    private void LoadFavorites()
    {
        var savedFavorites = _favoritesStore.LoadFavorites();
        var candidates = savedFavorites.Count > 0 ? savedFavorites : GetDefaultFavorites();

        foreach (var favorite in candidates
                     .Where(f => !string.IsNullOrWhiteSpace(f.FullPath) && Directory.Exists(f.FullPath))
                     .GroupBy(f => f.FullPath, StringComparer.OrdinalIgnoreCase)
                     .Select(g => g.First()))
        {
            Favorites.Add(favorite);
        }
    }

    private void PersistFavorites()
    {
        _favoritesStore.SaveFavorites(Favorites);
    }

    public void ReorderFavorite(FavoriteLocation source, FavoriteLocation target)
    {
        var sourceIndex = Favorites.IndexOf(source);
        var targetIndex = Favorites.IndexOf(target);

        if (sourceIndex < 0 || targetIndex < 0 || sourceIndex == targetIndex)
        {
            return;
        }

        Favorites.Move(sourceIndex, targetIndex);
        PersistFavorites();
        StatusText = $"Reordered favorites ({Favorites.Count}).";
    }

    private FavoriteLocation[] GetDefaultFavorites()
    {
        var rootPath = Path.GetPathRoot(_fileSystemService.GetInitialDirectory()) ?? "/";
        var hardDrivePath = ResolveDefaultHardDrivePath(rootPath);
        var homePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        return
        [
            CreateFavorite("Home", homePath, "🏠"),
            CreateFavorite("Root", rootPath, "🌳"),
            CreateFavorite("Hard Drive", hardDrivePath, "💽")
        ];
    }

    private bool TryGetDefaultFavorite(string path, out FavoriteLocation favorite)
    {
        favorite = null!;
        var match = GetDefaultFavorites()
            .FirstOrDefault(f => f.FullPath.Equals(path, StringComparison.OrdinalIgnoreCase));

        if (match is null)
        {
            return false;
        }

        favorite = match;
        return true;
    }

    private static string ResolveDefaultHardDrivePath(string fallback)
    {
        const string volumesPath = "/Volumes";
        try
        {
            if (!Directory.Exists(volumesPath))
            {
                return fallback;
            }

            var volumes = Directory.EnumerateDirectories(volumesPath)
                .Select(Path.GetFileName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .OrderBy(name => name!.Contains("data", StringComparison.OrdinalIgnoreCase))
                .ThenBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (volumes.Count > 0)
            {
                return Path.Combine(volumesPath, volumes[0]!);
            }
        }
        catch
        {
            // Fall through to fallback.
        }

        return fallback;
    }

    private static FavoriteLocation CreateFavorite(string name, string path, string glyph)
    {
        return new FavoriteLocation
        {
            Name = name,
            FullPath = path,
            Glyph = glyph
        };
    }

    private static string GetDisplayNameForPath(string path)
    {
        var trimmed = path.TrimEnd(Path.DirectorySeparatorChar);
        var name = Path.GetFileName(trimmed);

        if (!string.IsNullOrWhiteSpace(name))
        {
            return name;
        }

        var root = Path.GetPathRoot(path);
        return string.IsNullOrWhiteSpace(root) ? path : root;
    }

    private bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
        {
            return false;
        }

        storage = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
