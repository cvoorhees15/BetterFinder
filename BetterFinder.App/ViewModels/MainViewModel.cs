using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BetterFinder.App.Models;
using BetterFinder.App.Models.Shortcuts;
using BetterFinder.App.Services;

namespace BetterFinder.App.ViewModels;

/// <summary>
/// The primary view model for <c>MainPage</c>. Manages all file-browser state including
/// the current directory, navigation history, breadcrumbs, favorites, and search.
/// Implements <see cref="INotifyPropertyChanged"/> so that the XAML bindings update
/// automatically when state changes.
/// </summary>
public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly IFileSystemService _fileSystemService;
    private readonly IFavoritesStore _favoritesStore;
    private readonly ISearchService _searchService;
    private readonly ISearchQueryStore _searchQueryStore;
    private readonly IShortcutStore _shortcutStore;
    private readonly List<string> _history = [];
    private string _currentPath;
    private string _statusText = string.Empty;
    private FileSystemEntry? _selectedEntry;
    private FavoriteLocation? _selectedFavorite;
    private BreadcrumbSegment? _selectedBreadcrumb;
    private int _historyIndex = -1;
    private string _searchQuery = string.Empty;
    private bool _isSearchActive;
    private bool _isFileNameSearch = true;
    private bool _showHiddenFiles;
    private bool _isListView = true;
    private bool _isControlPanelVisible;
    private bool _isShortcutSettingsVisible;
    private CancellationTokenSource? _searchCts;

    /// <summary>
    /// Initializes the view model, wires up all commands, loads persisted favorites
    /// and saved searches, then navigates to the initial directory.
    /// </summary>
    /// <param name="fileSystemService">Service for enumerating directory contents.</param>
    /// <param name="favoritesStore">Persistence store for favorite locations.</param>
    /// <param name="searchService">Service for performing async file searches.</param>
    /// <param name="searchQueryStore">Persistence store for saved search queries.</param>
    public MainViewModel(
        IFileSystemService fileSystemService,
        IFavoritesStore favoritesStore,
        ISearchService searchService,
        ISearchQueryStore searchQueryStore,
        IShortcutStore shortcutStore)
    {
        _fileSystemService = fileSystemService;
        _favoritesStore = favoritesStore;
        _searchService = searchService;
        _searchQueryStore = searchQueryStore;
        _shortcutStore = shortcutStore;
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
        SaveSearchCommand = new Command(SaveCurrentSearch);
        RemoveSavedSearchCommand = new Command<SavedSearch>(RemoveSavedSearch);
        RunSavedSearchCommand = new Command<SavedSearch>(RunSavedSearch);
        ClearSearchCommand = new Command(ClearSearch);
        FocusSearchCommand = new Command(FocusSearch);
        ToggleHiddenFilesCommand = new Command(() => ShowHiddenFiles = !ShowHiddenFiles);
        ToggleViewModeCommand = new Command(() => IsListView = !IsListView);
        ToggleSearchModeCommand = new Command(() => IsFileNameSearch = !IsFileNameSearch);
        ToggleControlsPanelCommand = new Command(ToggleControlsPanel);
        ToggleShortcutSettingsCommand = new Command(ToggleShortcutSettings);
        ApplyShortcutCommand = new Command<ShortcutBinding>(ApplyShortcutBinding);
        ResetShortcutCommand = new Command<ShortcutBinding>(ResetShortcutBinding);

        Entries = new ObservableCollection<FileSystemEntry>();
        Favorites = new ObservableCollection<FavoriteLocation>();
        Breadcrumbs = new ObservableCollection<BreadcrumbSegment>();
        SearchResults = new ObservableCollection<SearchResult>();
        SavedSearches = new ObservableCollection<SavedSearch>();
        ShortcutBindings = new ObservableCollection<ShortcutBinding>();

        LoadFavorites();
        LoadSavedSearches();
        LoadShortcuts();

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

    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler? ShortcutsChanged;

    public event EventHandler? SearchFocusRequested;

    /// <summary>Gets the collection of file-system entries for the current directory.</summary>
    public ObservableCollection<FileSystemEntry> Entries { get; }

    /// <summary>Gets the collection of pinned favorite locations shown in the sidebar.</summary>
    public ObservableCollection<FavoriteLocation> Favorites { get; }

    /// <summary>Gets the ordered breadcrumb segments representing the current path.</summary>
    public ObservableCollection<BreadcrumbSegment> Breadcrumbs { get; }

    /// <summary>Gets the collection of results from the most recent search operation.</summary>
    public ObservableCollection<SearchResult> SearchResults { get; }

    /// <summary>Gets the collection of user-saved search queries shown in the sidebar.</summary>
    public ObservableCollection<SavedSearch> SavedSearches { get; }

    /// <summary>Gets the editable shortcut bindings exposed in the controls drawer.</summary>
    public ObservableCollection<ShortcutBinding> ShortcutBindings { get; }

    /// <summary>Navigates to the path entered in the address bar (<see cref="CurrentPath"/>).</summary>
    public ICommand NavigateCommand { get; }

    /// <summary>Navigates to the parent of the current directory.</summary>
    public ICommand NavigateUpCommand { get; }

    /// <summary>Navigates back one step in the navigation history.</summary>
    public ICommand NavigateBackCommand { get; }

    /// <summary>Navigates forward one step in the navigation history.</summary>
    public ICommand NavigateForwardCommand { get; }

    /// <summary>Adds the current directory to the Favorites list.</summary>
    public ICommand AddFavoriteCommand { get; }

    /// <summary>Removes the current directory from the Favorites list.</summary>
    public ICommand RemoveFavoriteCommand { get; }

    /// <summary>Opens the selected <see cref="FileSystemEntry"/> (navigates if directory, shows status if file).</summary>
    public ICommand OpenSelectedCommand { get; }

    /// <summary>Navigates to the path of the given <see cref="FavoriteLocation"/>.</summary>
    public ICommand OpenFavoriteCommand { get; }

    /// <summary>Navigates to the path represented by the given <see cref="BreadcrumbSegment"/>.</summary>
    public ICommand NavigateToBreadcrumbCommand { get; }

    /// <summary>Saves the current search query as a new <see cref="SavedSearch"/> entry.</summary>
    public ICommand SaveSearchCommand { get; }

    /// <summary>Removes the given <see cref="SavedSearch"/> from the saved-searches list.</summary>
    public ICommand RemoveSavedSearchCommand { get; }

    /// <summary>Loads and executes the given <see cref="SavedSearch"/>.</summary>
    public ICommand RunSavedSearchCommand { get; }

    /// <summary>Clears the current search query and returns to the directory view.</summary>
    public ICommand ClearSearchCommand { get; }

    /// <summary>Opens the controls panel if needed and moves focus to the search field.</summary>
    public ICommand FocusSearchCommand { get; }

    /// <summary>Toggles <see cref="ShowHiddenFiles"/> between <see langword="true"/> and <see langword="false"/>.</summary>
    public ICommand ToggleHiddenFilesCommand { get; }

    /// <summary>Toggles <see cref="IsListView"/> between list view and icon grid view.</summary>
    public ICommand ToggleViewModeCommand { get; }

    /// <summary>Toggles the active search mode between name and content search.</summary>
    public ICommand ToggleSearchModeCommand { get; }

    /// <summary>Shows or hides the controls panel.</summary>
    public ICommand ToggleControlsPanelCommand { get; }

    /// <summary>Shows or hides the shortcut editor inside the controls panel.</summary>
    public ICommand ToggleShortcutSettingsCommand { get; }

    /// <summary>Validates and persists the edited shortcut for a single action.</summary>
    public ICommand ApplyShortcutCommand { get; }

    /// <summary>Resets the edited shortcut for a single action back to its default value.</summary>
    public ICommand ResetShortcutCommand { get; }

    /// <summary>
    /// Gets or sets the absolute path shown in the address bar.
    /// Setting this property does not navigate; use <see cref="NavigateCommand"/> to navigate.
    /// </summary>
    public string CurrentPath
    {
        get => _currentPath;
        set => SetProperty(ref _currentPath, value);
    }

    /// <summary>Gets the status bar text describing the current state (item count, search results, errors).</summary>
    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    /// <summary>
    /// Gets or sets the active search query string.
    /// Changing this property triggers a debounced async search automatically.
    /// </summary>
    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetProperty(ref _searchQuery, value))
            {
                OnSearchQueryChanged();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether a search is currently active (query is non-empty).
    /// Controls which view is shown: the directory listing or the search results list.
    /// </summary>
    public bool IsSearchActive
    {
        get => _isSearchActive;
        private set
        {
            if (SetProperty(ref _isSearchActive, value))
            {
                OnPropertyChanged(nameof(IsDirectoryListVisible));
                OnPropertyChanged(nameof(IsIconGridVisible));
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the search mode is file-name matching.
    /// <see langword="true"/> = <see cref="SearchMode.FileName"/>; <see langword="false"/> = <see cref="SearchMode.FileContent"/>.
    /// Changing this while a search is active re-runs the search with the new mode.
    /// </summary>
    public bool IsFileNameSearch
    {
        get => _isFileNameSearch;
        set
        {
            if (SetProperty(ref _isFileNameSearch, value))
            {
                OnPropertyChanged(nameof(SearchModeButtonText));

                if (IsSearchActive)
                {
                    OnSearchQueryChanged();
                }
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether hidden entries (names starting with <c>.</c>)
    /// are included in the directory listing and search results.
    /// Toggling this value immediately refreshes the current view.
    /// </summary>
    public bool ShowHiddenFiles
    {
        get => _showHiddenFiles;
        set
        {
            if (SetProperty(ref _showHiddenFiles, value))
            {
                OnPropertyChanged(nameof(HiddenFilesButtonText));

                if (IsSearchActive)
                    OnSearchQueryChanged();
                else
                    LoadPath(CurrentPath, false);
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the directory contents are shown as a vertical list.
    /// When <see langword="false"/>, an icon grid is shown instead.
    /// Changing this value immediately switches the active view.
    /// </summary>
    public bool IsListView
    {
        get => _isListView;
        set
        {
            if (SetProperty(ref _isListView, value))
            {
                OnPropertyChanged(nameof(IsDirectoryListVisible));
                OnPropertyChanged(nameof(IsIconGridVisible));
                OnPropertyChanged(nameof(ViewModeButtonText));
            }
        }
    }

    /// <summary>Gets or sets a value indicating whether the hidden controls drawer is visible.</summary>
    public bool IsControlPanelVisible
    {
        get => _isControlPanelVisible;
        set => SetProperty(ref _isControlPanelVisible, value);
    }

    /// <summary>Gets or sets a value indicating whether the shortcut editor section is visible.</summary>
    public bool IsShortcutSettingsVisible
    {
        get => _isShortcutSettingsVisible;
        set
        {
            if (SetProperty(ref _isShortcutSettingsVisible, value))
            {
                OnPropertyChanged(nameof(ShortcutSettingsButtonText));
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether the directory list view should be visible.
    /// <see langword="true"/> when no search is active and <see cref="IsListView"/> is <see langword="true"/>.
    /// </summary>
    public bool IsDirectoryListVisible => !IsSearchActive && IsListView;

    /// <summary>
    /// Gets a value indicating whether the icon grid view should be visible.
    /// <see langword="true"/> when no search is active and <see cref="IsListView"/> is <see langword="false"/>.
    /// </summary>
    public bool IsIconGridVisible => !IsSearchActive && !IsListView;

    /// <summary>Gets the label shown on the search-mode toggle button.</summary>
    public string SearchModeButtonText => IsFileNameSearch ? "Mode: Name" : "Mode: Content";

    /// <summary>Gets the label shown on the view-mode toggle button.</summary>
    public string ViewModeButtonText => IsListView ? "View: List" : "View: Icons";

    /// <summary>Gets the label shown on the hidden-files toggle button.</summary>
    public string HiddenFilesButtonText => ShowHiddenFiles ? "Hidden: On" : "Hidden: Off";

    /// <summary>Gets the label shown on the shortcut editor toggle button.</summary>
    public string ShortcutSettingsButtonText => IsShortcutSettingsVisible ? "Hide Shortcuts" : "Edit Shortcuts";

    /// <summary>Gets a value indicating whether back navigation is available.</summary>
    public bool CanNavigateBack => _historyIndex > 0;

    /// <summary>Gets a value indicating whether forward navigation is available.</summary>
    public bool CanNavigateForward => _historyIndex >= 0 && _historyIndex < _history.Count - 1;

    /// <summary>Gets a value indicating whether the current directory has a navigable parent.</summary>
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

    /// <summary>
    /// Gets or sets the selected entry in the directory listing.
    /// Single-click selection is kept so the UI can highlight the active file or folder.
    /// Opening is handled separately by double-click gestures.
    /// </summary>
    public FileSystemEntry? SelectedEntry
    {
        get => _selectedEntry;
        set
        {
            if (ReferenceEquals(_selectedEntry, value))
            {
                return;
            }

            if (_selectedEntry is not null)
            {
                _selectedEntry.IsSelected = false;
            }

            if (SetProperty(ref _selectedEntry, value) && value is not null)
            {
                value.IsSelected = true;
            }
        }
    }

    /// <summary>
    /// Gets or sets the selected favorite in the sidebar.
    /// Setting a non-null value immediately navigates to the favorite's path and resets the selection.
    /// </summary>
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

    /// <summary>
    /// Gets or sets the selected breadcrumb segment.
    /// Setting a non-null value immediately navigates to that path and resets the selection.
    /// </summary>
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

    /// <summary>
    /// Validates <see cref="CurrentPath"/> and navigates to it if the directory exists.
    /// </summary>
    private void NavigateToCurrentPath()
    {
        if (string.IsNullOrWhiteSpace(CurrentPath) || !Directory.Exists(CurrentPath))
        {
            StatusText = "Directory does not exist.";
            return;
        }

        LoadPath(CurrentPath, true);
    }

    /// <summary>Navigates to the parent directory of <see cref="CurrentPath"/>.</summary>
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

    /// <summary>Moves one step back in the navigation history without adding a new history entry.</summary>
    private void NavigateBack()
    {
        if (!CanNavigateBack)
        {
            return;
        }

        _historyIndex--;
        LoadPath(_history[_historyIndex], false);
    }

    /// <summary>Moves one step forward in the navigation history without adding a new history entry.</summary>
    private void NavigateForward()
    {
        if (!CanNavigateForward)
        {
            return;
        }

        _historyIndex++;
        LoadPath(_history[_historyIndex], false);
    }

    /// <summary>Navigates to the path stored in the given <paramref name="favorite"/>.</summary>
    /// <param name="favorite">The favorite to open, or <see langword="null"/> to do nothing.</param>
    private void OpenFavorite(FavoriteLocation? favorite)
    {
        if (favorite is null)
        {
            return;
        }

        LoadPath(favorite.FullPath, true);
    }

    /// <summary>
    /// Adds <see cref="CurrentPath"/> to the <see cref="Favorites"/> collection and persists it.
    /// Uses a well-known icon for common paths (Home, Root, Hard Drive) and a generic star icon otherwise.
    /// Does nothing if the path is invalid or already in favorites.
    /// </summary>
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

    /// <summary>
    /// Removes the favorite matching <see cref="CurrentPath"/> from <see cref="Favorites"/> and persists the change.
    /// Does nothing if the current path is not in favorites.
    /// </summary>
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

    /// <summary>Shows or hides the controls panel. Opening it also primes the search field for focus.</summary>
    private void ToggleControlsPanel()
    {
        if (IsControlPanelVisible)
        {
            IsControlPanelVisible = false;
            IsShortcutSettingsVisible = false;
            return;
        }

        IsControlPanelVisible = true;
        SearchFocusRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Ensures the controls panel is open and requests focus for the search box.</summary>
    private void FocusSearch()
    {
        IsControlPanelVisible = true;
        SearchFocusRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Shows or hides the shortcut editor section within the controls panel.</summary>
    private void ToggleShortcutSettings()
    {
        if (!IsControlPanelVisible)
        {
            IsControlPanelVisible = true;
        }

        IsShortcutSettingsVisible = !IsShortcutSettingsVisible;
    }

    /// <summary>Navigates to the path stored in the given breadcrumb segment.</summary>
    /// <param name="breadcrumb">The segment to navigate to, or <see langword="null"/> to do nothing.</param>
    private void NavigateToBreadcrumb(BreadcrumbSegment? breadcrumb)
    {
        if (breadcrumb is null)
        {
            return;
        }

        LoadPath(breadcrumb.FullPath, true);
    }

    /// <summary>
    /// Opens a file-system entry: navigates into it if it is a directory,
    /// or updates the status bar with the file name if it is a file.
    /// To open a file with its default application, use <see cref="OpenFile"/>.
    /// </summary>
    /// <param name="entry">The entry to open, or <see langword="null"/> to do nothing.</param>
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

    /// <summary>
    /// Opens a file at <paramref name="path"/> using the operating system's default application
    /// (the equivalent of double-clicking the file in Finder or Explorer).
    /// Updates <see cref="StatusText"/> with the outcome.
    /// </summary>
    /// <param name="path">The absolute path of the file to open.</param>
    public void OpenFile(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
            StatusText = $"Opened: {Path.GetFileName(path)}";
        }
        catch (Exception ex)
        {
            StatusText = $"Could not open \"{Path.GetFileName(path)}\": {ex.Message}";
        }
    }

    /// <summary>
    /// Core navigation method: sets <see cref="CurrentPath"/>, reloads <see cref="Entries"/>,
    /// rebuilds <see cref="Breadcrumbs"/>, and optionally pushes the path onto the history stack.
    /// </summary>
    /// <param name="path">The absolute directory path to navigate to.</param>
    /// <param name="addToHistory">
    /// <see langword="true"/> to record the path in navigation history;
    /// <see langword="false"/> when navigating via back/forward to avoid duplicating history entries.
    /// </param>
    private void LoadPath(string path, bool addToHistory)
    {
        if (!Directory.Exists(path))
        {
            StatusText = "Directory does not exist.";
            return;
        }

        CurrentPath = path;
        SelectedEntry = null;
        Entries.Clear();
        UpdateBreadcrumbs(path);

        if (addToHistory)
        {
            PushHistory(path);
        }

        var entries = _fileSystemService.GetEntries(path);
        foreach (var entry in entries)
        {
            if (!ShowHiddenFiles && IsHiddenEntry(entry.Name))
            {
                continue;
            }

            Entries.Add(entry);
        }

        OnPropertyChanged(nameof(CanNavigateBack));
        OnPropertyChanged(nameof(CanNavigateForward));
        OnPropertyChanged(nameof(CanNavigateUp));
        StatusText = $"{Entries.Count} item(s) in {path}";
    }

    /// <summary>
    /// Appends <paramref name="path"/> to the navigation history, truncating any forward entries
    /// that would be unreachable after the new navigation. No-ops if the path matches the current history entry.
    /// </summary>
    /// <param name="path">The path to push onto the history stack.</param>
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

    /// <summary>
    /// Rebuilds the <see cref="Breadcrumbs"/> collection for the given path by splitting it
    /// into its root and individual directory segments, each with its cumulative full path.
    /// </summary>
    /// <param name="fullPath">The absolute path to decompose into breadcrumb segments.</param>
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

    /// <summary>
    /// Loads favorites from the persistence store. Falls back to the built-in default favorites
    /// (Home, Root, Hard Drive) when no saved favorites exist.
    /// Deduplicates by path and filters out paths that no longer exist on disk.
    /// </summary>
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

    /// <summary>Persists the current <see cref="Favorites"/> collection to the favorites store.</summary>
    private void PersistFavorites()
    {
        _favoritesStore.SaveFavorites(Favorites);
    }

    /// <summary>
    /// Moves <paramref name="source"/> to the position currently occupied by <paramref name="target"/>
    /// in the <see cref="Favorites"/> collection and persists the new order.
    /// </summary>
    /// <param name="source">The favorite being dragged.</param>
    /// <param name="target">The favorite being dropped onto.</param>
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

    /// <summary>
    /// Builds the three default favorites shown on first launch: Home, Root, and Hard Drive.
    /// The Hard Drive path is resolved via <see cref="IFileSystemService.ResolveDefaultHardDrivePath"/>.
    /// </summary>
    /// <returns>An array of three default <see cref="FavoriteLocation"/> instances.</returns>
    private FavoriteLocation[] GetDefaultFavorites()
    {
        var rootPath = Path.GetPathRoot(_fileSystemService.GetInitialDirectory()) ?? "/";
        var hardDrivePath = _fileSystemService.ResolveDefaultHardDrivePath(rootPath);
        var homePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        return
        [
            CreateFavorite("Home", homePath, "home"),
            CreateFavorite("Root", rootPath, "tree"),
            CreateFavorite("Hard Drive", hardDrivePath, "hard-drive")
        ];
    }

    /// <summary>
    /// Attempts to find a default favorite (Home, Root, Hard Drive) for the given path,
    /// so that well-known locations get their canonical icon and name rather than a generic star.
    /// </summary>
    /// <param name="path">The path to look up.</param>
    /// <param name="favorite">
    /// When this method returns <see langword="true"/>, contains the matching default favorite.
    /// </param>
    /// <returns><see langword="true"/> if a matching default favorite was found; otherwise <see langword="false"/>.</returns>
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

    /// <summary>Creates a new <see cref="FavoriteLocation"/> with the given display name, path, and icon glyph.</summary>
    /// <param name="name">Display label for the sidebar entry.</param>
    /// <param name="path">Absolute file-system path.</param>
    /// <param name="glyph">Icon identifier passed to <see cref="AppIconMapper.GetFavoriteIcon"/>.</param>
    /// <returns>A new <see cref="FavoriteLocation"/> instance.</returns>
    private static FavoriteLocation CreateFavorite(string name, string path, string glyph)
    {
        return new FavoriteLocation
        {
            Name = name,
            FullPath = path,
            Glyph = glyph
        };
    }

    /// <summary>
    /// Derives a human-friendly display name from a path by returning the last
    /// directory component, or the root (e.g. <c>/</c>) when the path has no components.
    /// </summary>
    /// <param name="path">The absolute path to derive a name from.</param>
    /// <returns>A short display name suitable for a sidebar label.</returns>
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

    // ── Search ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Called whenever <see cref="SearchQuery"/> changes.
    /// Cancels any in-flight search, clears results if the query is empty,
    /// or starts a new debounced search task.
    /// </summary>
    private void OnSearchQueryChanged()
    {
        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _searchCts = null;

        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            IsSearchActive = false;
            SearchResults.Clear();
            StatusText = $"{Entries.Count} item(s) in {CurrentPath}";
            return;
        }

        IsSearchActive = true;
        var cts = new CancellationTokenSource();
        _searchCts = cts;
        _ = RunSearchAsync(cts.Token);
    }

    /// <summary>
    /// Executes the active search with a 300 ms debounce delay, streaming results from
    /// <see cref="ISearchService.SearchAsync"/> onto the main thread.
    /// Silently exits on cancellation (expected when the user continues typing).
    /// </summary>
    /// <param name="ct">Token that is cancelled when the query changes.</param>
    private async Task RunSearchAsync(CancellationToken ct)
    {
        try
        {
            await Task.Delay(300, ct);
            MainThread.BeginInvokeOnMainThread(() =>
            {
                SearchResults.Clear();
                StatusText = "Searching\u2026";
            });

            var mode = IsFileNameSearch ? SearchMode.FileName : SearchMode.FileContent;
            await foreach (var result in _searchService.SearchAsync(CurrentPath, SearchQuery, mode, ct))
            {
                if (!ShowHiddenFiles && IsHiddenEntry(result.Name))
                {
                    continue;
                }

                var captured = result;
                MainThread.BeginInvokeOnMainThread(() => SearchResults.Add(captured));
            }

            if (!ct.IsCancellationRequested)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                    StatusText = $"{SearchResults.Count} result(s) for \u201c{SearchQuery}\u201d");
            }
        }
        catch (OperationCanceledException) { /* expected on new keystrokes */ }
    }

    /// <summary>
    /// Saves the current <see cref="SearchQuery"/> and active mode as a new <see cref="SavedSearch"/>,
    /// truncating the name to 30 characters if necessary, then persists the updated list.
    /// Does nothing if the query is empty.
    /// </summary>
    private void SaveCurrentSearch()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            return;
        }

        var mode = IsFileNameSearch ? SearchMode.FileName : SearchMode.FileContent;
        var name = SearchQuery.Length > 30 ? SearchQuery[..30] + "\u2026" : SearchQuery;

        var saved = new SavedSearch
        {
            Name = name,
            Query = SearchQuery,
            Mode = mode
        };

        SavedSearches.Add(saved);
        _searchQueryStore.SaveSearches(SavedSearches);
        StatusText = $"Saved search: \u201c{name}\u201d";
    }

    /// <summary>
    /// Removes <paramref name="search"/> from <see cref="SavedSearches"/> and persists the updated list.
    /// </summary>
    /// <param name="search">The saved search to remove, or <see langword="null"/> to do nothing.</param>
    private void RemoveSavedSearch(SavedSearch? search)
    {
        if (search is null)
        {
            return;
        }

        SavedSearches.Remove(search);
        _searchQueryStore.SaveSearches(SavedSearches);
    }

    /// <summary>
    /// Loads and executes a previously saved search by restoring its mode and query,
    /// which triggers <see cref="OnSearchQueryChanged"/> automatically.
    /// </summary>
    /// <param name="search">The saved search to run, or <see langword="null"/> to do nothing.</param>
    private void RunSavedSearch(SavedSearch? search)
    {
        if (search is null)
        {
            return;
        }

        _isFileNameSearch = search.Mode == SearchMode.FileName;
        OnPropertyChanged(nameof(IsFileNameSearch));
        SearchQuery = search.Query;
    }

    /// <summary>
    /// Cancels any running search, clears <see cref="SearchQuery"/> and <see cref="SearchResults"/>,
    /// and restores the directory listing view.
    /// </summary>
    private void ClearSearch()
    {
        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _searchCts = null;

        _searchQuery = string.Empty;
        OnPropertyChanged(nameof(SearchQuery));

        IsSearchActive = false;
        SearchResults.Clear();
        StatusText = $"{Entries.Count} item(s) in {CurrentPath}";
    }

    /// <summary>Returns the active shortcut binding for the given action identifier, if present.</summary>
    public ShortcutBinding? GetShortcutBinding(string actionId)
    {
        return ShortcutBindings.FirstOrDefault(binding =>
            binding.ActionId.Equals(actionId, StringComparison.OrdinalIgnoreCase));
    }

    private void LoadShortcuts()
    {
        var savedShortcuts = _shortcutStore.LoadShortcuts()
            .ToDictionary(shortcut => shortcut.ActionId, StringComparer.OrdinalIgnoreCase);
        var usedShortcuts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var definition in GetDefaultShortcutDefinitions())
        {
            var shortcutText = definition.DefaultShortcut;
            if (savedShortcuts.TryGetValue(definition.ActionId, out var savedShortcut)
                && ShortcutGestureParser.TryNormalize(savedShortcut.ShortcutText, out var normalizedShortcut, out _)
                && usedShortcuts.Add(normalizedShortcut))
            {
                shortcutText = normalizedShortcut;
            }
            else if (ShortcutGestureParser.TryNormalize(definition.DefaultShortcut, out var normalizedDefault, out _)
                     && usedShortcuts.Add(normalizedDefault))
            {
                shortcutText = normalizedDefault;
            }

            ShortcutBindings.Add(new ShortcutBinding(
                definition.ActionId,
                definition.Title,
                definition.Description,
                definition.DefaultShortcut,
                shortcutText));
        }

        PersistShortcuts();
    }

    private void ApplyShortcutBinding(ShortcutBinding? binding)
    {
        if (binding is null)
        {
            return;
        }

        binding.ErrorText = string.Empty;

        if (!ShortcutGestureParser.TryNormalize(binding.EditorText, out var normalizedShortcut, out var error))
        {
            binding.ErrorText = error;
            StatusText = error;
            return;
        }

        var conflictingBinding = ShortcutBindings.FirstOrDefault(candidate =>
            !ReferenceEquals(candidate, binding)
            && candidate.ShortcutText.Equals(normalizedShortcut, StringComparison.OrdinalIgnoreCase));

        if (conflictingBinding is not null)
        {
            var duplicateError = $"Shortcut already used by {conflictingBinding.Title}.";
            binding.ErrorText = duplicateError;
            StatusText = duplicateError;
            return;
        }

        binding.ShortcutText = normalizedShortcut;
        PersistShortcuts();
        ShortcutsChanged?.Invoke(this, EventArgs.Empty);
        StatusText = $"Updated shortcut: {binding.Title} ({binding.DisplayShortcutText})";
    }

    private void ResetShortcutBinding(ShortcutBinding? binding)
    {
        if (binding is null)
        {
            return;
        }

        binding.EditorText = binding.DefaultShortcut;
        binding.ErrorText = string.Empty;
        ApplyShortcutBinding(binding);
    }

    /// <summary>Loads saved searches from the persistence store into <see cref="SavedSearches"/>.</summary>
    private void LoadSavedSearches()
    {
        foreach (var search in _searchQueryStore.LoadSearches())
        {
            SavedSearches.Add(search);
        }
    }

    /// <summary>
    /// Moves <paramref name="source"/> to the position currently occupied by <paramref name="target"/>
    /// in the <see cref="SavedSearches"/> collection and persists the new order.
    /// </summary>
    /// <param name="source">The saved search being dragged.</param>
    /// <param name="target">The saved search being dropped onto.</param>
    public void ReorderSavedSearch(SavedSearch source, SavedSearch target)
    {
        var sourceIndex = SavedSearches.IndexOf(source);
        var targetIndex = SavedSearches.IndexOf(target);

        if (sourceIndex < 0 || targetIndex < 0 || sourceIndex == targetIndex)
        {
            return;
        }

        SavedSearches.Move(sourceIndex, targetIndex);
        _searchQueryStore.SaveSearches(SavedSearches);
    }

    private void PersistShortcuts()
    {
        _shortcutStore.SaveShortcuts(ShortcutBindings.Select(binding => new ShortcutPreference
        {
            ActionId = binding.ActionId,
            ShortcutText = binding.ShortcutText
        }));
    }

    private static ShortcutDefinition[] GetDefaultShortcutDefinitions()
    {
        return
        [
            new(ShortcutActions.ToggleControlsPanel, "Toggle controls panel", "Show or hide the hidden controls drawer.", "Primary+K"),
            new(ShortcutActions.FocusSearch, "Focus search", "Open the controls drawer and focus the search field.", "Primary+F"),
            new(ShortcutActions.ToggleSearchMode, "Toggle search mode", "Switch between file-name and file-content search.", "Primary+Shift+F"),
            new(ShortcutActions.SaveSearch, "Save search", "Save the current search query to the sidebar.", "Primary+S"),
            new(ShortcutActions.ClearSearch, "Clear search", "Clear the current search and return to the folder view.", "Primary+Shift+X"),
            new(ShortcutActions.ToggleHiddenFiles, "Toggle hidden files", "Show or hide dot-prefixed entries.", "Primary+H"),
            new(ShortcutActions.ToggleViewMode, "Toggle view mode", "Switch between list and icon-grid views.", "Primary+L"),
            new(ShortcutActions.AddFavorite, "Add favorite", "Pin the current folder to favorites.", "Primary+D"),
            new(ShortcutActions.RemoveFavorite, "Remove favorite", "Remove the current folder from favorites.", "Primary+Shift+D")
        ];
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Returns <see langword="true"/> when <paramref name="name"/> represents a hidden
    /// file-system entry. On Unix/macOS, entries whose names begin with <c>.</c> are
    /// conventionally hidden.
    /// </summary>
    /// <param name="name">The file or directory name to test.</param>
    private static bool IsHiddenEntry(string name) => name.StartsWith('.');

    // ── Infrastructure ───────────────────────────────────────────────────────

    /// <summary>
    /// Sets <paramref name="storage"/> to <paramref name="value"/> and raises
    /// <see cref="PropertyChanged"/> if the value actually changed.
    /// </summary>
    /// <typeparam name="T">The property type.</typeparam>
    /// <param name="storage">A reference to the backing field.</param>
    /// <param name="value">The new value to assign.</param>
    /// <param name="propertyName">The property name; populated automatically by the compiler.</param>
    /// <returns><see langword="true"/> if the value changed; otherwise <see langword="false"/>.</returns>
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

    /// <summary>Raises the <see cref="PropertyChanged"/> event for the specified property.</summary>
    /// <param name="propertyName">The property name; populated automatically by the compiler.</param>
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private readonly record struct ShortcutDefinition(
        string ActionId,
        string Title,
        string Description,
        string DefaultShortcut);
}
