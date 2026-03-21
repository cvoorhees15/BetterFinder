using BetterFinder.App.Models.Shortcuts;
using BetterFinder.App.Services;
using MauiIcons.Core;

namespace BetterFinder.App;

/// <summary>
/// The main (and only) content page of BetterFinder, presenting the sidebar
/// (favorites and saved searches) alongside the file-browser and search panels.
/// This code-behind handles all gesture and pointer events for drag-and-drop reordering,
/// hover/press state management, and search-mode toggling; business logic is delegated
/// to <see cref="ViewModels.MainViewModel"/> via data bindings and commands.
/// </summary>
public partial class MainPage : ContentPage
{
    /// <summary>The favorite item currently being dragged for reordering, if any.</summary>
    private Models.FavoriteLocation? _draggedFavorite;

    /// <summary>The saved-search item currently being dragged for reordering, if any.</summary>
    private Models.SavedSearch? _draggedSavedSearch;

    private readonly Dictionary<string, MenuFlyoutItem> _shortcutMenuItems = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Initializes the page, sets up the MauiIcon toolkit, and binds the
    /// <see cref="ViewModels.MainViewModel"/> to the page's binding context.
    /// If initialization fails, a scrollable error label is shown instead of the normal UI.
    /// </summary>
    /// <param name="viewModel">The view model resolved from the DI container.</param>
    public MainPage(ViewModels.MainViewModel viewModel)
    {
        try
        {
            InitializeComponent();
            _ = new MauiIcon();
            BindingContext = viewModel;
            ConfigureShortcutMenu(viewModel);
            viewModel.ShortcutsChanged += OnShortcutsChanged;
            viewModel.SearchFocusRequested += OnSearchFocusRequested;
        }
        catch (Exception ex)
        {
            Title = "Startup Error";
            Content = new ScrollView
            {
                Content = new Label
                {
                    Text = ex.ToString(),
                    Margin = new Thickness(16)
                }
            };
        }
    }

    private void ConfigureShortcutMenu(ViewModels.MainViewModel viewModel)
    {
        _shortcutMenuItems[ShortcutActions.ToggleControlsPanel] = ToggleControlsMenuItem;
        _shortcutMenuItems[ShortcutActions.FocusSearch] = FocusSearchMenuItem;
        _shortcutMenuItems[ShortcutActions.ToggleSearchMode] = ToggleSearchModeMenuItem;
        _shortcutMenuItems[ShortcutActions.SaveSearch] = SaveSearchMenuItem;
        _shortcutMenuItems[ShortcutActions.ClearSearch] = ClearSearchMenuItem;
        _shortcutMenuItems[ShortcutActions.ToggleHiddenFiles] = ToggleHiddenFilesMenuItem;
        _shortcutMenuItems[ShortcutActions.ToggleViewMode] = ToggleViewModeMenuItem;
        _shortcutMenuItems[ShortcutActions.AddFavorite] = AddFavoriteMenuItem;
        _shortcutMenuItems[ShortcutActions.RemoveFavorite] = RemoveFavoriteMenuItem;

        RefreshShortcutMenu(viewModel);
    }

    private void OnShortcutsChanged(object? sender, EventArgs e)
    {
        if (BindingContext is ViewModels.MainViewModel vm)
        {
            RefreshShortcutMenu(vm);
        }
    }

    private void RefreshShortcutMenu(ViewModels.MainViewModel viewModel)
    {
        foreach (var (actionId, menuItem) in _shortcutMenuItems)
        {
            menuItem.KeyboardAccelerators.Clear();

            var binding = viewModel.GetShortcutBinding(actionId);
            if (binding is null)
            {
                continue;
            }

            if (ShortcutGestureParser.TryCreateKeyboardAccelerator(binding.ShortcutText, out var accelerator))
            {
                menuItem.KeyboardAccelerators.Add(accelerator);
            }
        }
    }

    private async void OnSearchFocusRequested(object? sender, EventArgs e)
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (BindingContext is not ViewModels.MainViewModel { IsControlPanelVisible: true })
            {
                return;
            }

            await Task.Delay(50);
            SearchEntry.Focus();

            if (SearchEntry.Text is not null)
            {
                SearchEntry.CursorPosition = SearchEntry.Text.Length;
                SearchEntry.SelectionLength = 0;
            }
        });
    }

    private void OnApplyShortcutClicked(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: ShortcutBinding binding })
        {
            return;
        }

        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.ApplyShortcutCommand.Execute(binding);
        }
    }

    private void OnResetShortcutClicked(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: ShortcutBinding binding })
        {
            return;
        }

        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.ResetShortcutCommand.Execute(binding);
        }
    }

    // ── Favorites ────────────────────────────────────────────────────────────

    /// <summary>
    /// Raised when a drag gesture begins on a favorite item.
    /// Records the dragged favorite and stores its path in the drag data payload.
    /// </summary>
    private void OnFavoriteDragStarting(object? sender, DragStartingEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        _draggedFavorite = favorite;
        ClearFavoriteInteractionStates();
        e.Data.Text = favorite.FullPath;
    }

    /// <summary>
    /// Raised when a favorite item is tapped.
    /// Briefly sets <c>IsPressed</c> for visual feedback, then navigates to the favorite's path.
    /// </summary>
    private async void OnFavoriteTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        favorite.IsPressed = true;

        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.OpenFavoriteCommand.Execute(favorite);
        }

        await Task.Delay(110);
        favorite.IsPressed = false;
        favorite.IsHovered = false;
    }

    /// <summary>Raised when the pointer enters a favorite item; sets its <c>IsHovered</c> state.</summary>
    private void OnFavoritePointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        favorite.IsHovered = true;
    }

    /// <summary>Raised when the pointer leaves a favorite item; clears its hover and press states.</summary>
    private void OnFavoritePointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        favorite.IsHovered = false;
        favorite.IsPressed = false;
    }

    /// <summary>
    /// Raised when a drag enters a favorite item.
    /// Clears all drop-target states and marks the hovered item as the current drop target.
    /// </summary>
    private void OnFavoriteDragOver(object? sender, DragEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        ClearFavoriteInteractionStates();
        favorite.IsDropTarget = true;
    }

    /// <summary>Raised when a drag leaves a favorite item; clears its drop-target state.</summary>
    private void OnFavoriteDragLeave(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        favorite.IsDropTarget = false;
    }

    /// <summary>
    /// Raised when a dragged favorite is dropped onto another favorite item.
    /// Delegates reordering to <see cref="ViewModels.MainViewModel.ReorderFavorite"/>.
    /// </summary>
    private void OnFavoriteDrop(object? sender, DropEventArgs e)
    {
        if (_draggedFavorite is null)
        {
            return;
        }

        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation targetFavorite })
        {
            return;
        }

        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.ReorderFavorite(_draggedFavorite, targetFavorite);
        }

        ClearFavoriteInteractionStates();
        _draggedFavorite = null;
    }

    /// <summary>
    /// Resets the hover, press, and drop-target states on all favorites.
    /// Called before setting a new interaction state to ensure only one item is highlighted at a time.
    /// </summary>
    private void ClearFavoriteInteractionStates()
    {
        if (BindingContext is not ViewModels.MainViewModel vm)
        {
            return;
        }

        foreach (var favorite in vm.Favorites)
        {
            favorite.IsDropTarget = false;
            favorite.IsHovered = false;
            favorite.IsPressed = false;
        }
    }

    // ── Directory view ───────────────────────────────────────────────────────

    /// <summary>
    /// Raised when an entry in the directory listing is single-tapped.
    /// Updates the active selection so the item stays highlighted.
    /// </summary>
    private void OnEntryTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FileSystemEntry entry })
        {
            return;
        }

        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.SelectedEntry = entry;
        }
    }

    /// <summary>
    /// Raised when the pointer enters a directory entry; enables hover highlighting.
    /// </summary>
    private void OnEntryPointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FileSystemEntry entry })
        {
            return;
        }

        entry.IsHovered = true;
    }

    /// <summary>
    /// Raised when the pointer exits a directory entry; clears hover highlighting.
    /// </summary>
    private void OnEntryPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FileSystemEntry entry })
        {
            return;
        }

        entry.IsHovered = false;
    }

    /// <summary>
    /// Raised when an entry in the directory listing is double-tapped.
    /// Navigates into directories (same as single-tap) and opens files
    /// with the operating system's default application.
    /// </summary>
    private void OnEntryDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FileSystemEntry entry })
        {
            return;
        }

        if (BindingContext is not ViewModels.MainViewModel vm)
        {
            return;
        }

        if (entry.IsDirectory)
        {
            vm.OpenFavoriteCommand.Execute(new Models.FavoriteLocation
            {
                Name = entry.Name,
                FullPath = entry.FullPath,
                Glyph = "folder"
            });
        }
        else
        {
            vm.OpenFile(entry.FullPath);
        }
    }

    // ── Search toolbar ───────────────────────────────────────────────────────

    /// <summary>
    /// Raised when the "Name" mode button is clicked in the search toolbar segmented control.
    /// Switches the active search mode to <see cref="Models.SearchMode.FileName"/>.
    /// </summary>
    private void OnFileNameModeClicked(object? sender, EventArgs e)
    {
        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.IsFileNameSearch = true;
        }
    }

    /// <summary>
    /// Raised when the "Content" mode button is clicked in the search toolbar segmented control.
    /// Switches the active search mode to <see cref="Models.SearchMode.FileContent"/>.
    /// </summary>
    private void OnFileContentModeClicked(object? sender, EventArgs e)
    {
        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.IsFileNameSearch = false;
        }
    }

    /// <summary>
    /// Raised when a search result row is tapped.
    /// Clears the active search and navigates to the directory containing the tapped result
    /// (or to the result itself if it is a directory).
    /// </summary>
    private void OnSearchResultTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SearchResult result })
        {
            return;
        }

        if (BindingContext is not ViewModels.MainViewModel vm)
        {
            return;
        }

        var navigateTo = result.IsDirectory
            ? result.FullPath
            : Path.GetDirectoryName(result.FullPath);

        if (string.IsNullOrWhiteSpace(navigateTo))
        {
            return;
        }

        vm.ClearSearchCommand.Execute(null);
        vm.OpenFavoriteCommand.Execute(new Models.FavoriteLocation
        {
            Name = Path.GetFileName(navigateTo.TrimEnd(Path.DirectorySeparatorChar)),
            FullPath = navigateTo,
            Glyph = "folder"
        });
    }

    // ── Saved Searches ───────────────────────────────────────────────────────

    /// <summary>
    /// Raised when a saved-search item is tapped.
    /// Briefly sets <c>IsPressed</c> for visual feedback, then executes the saved search.
    /// </summary>
    private async void OnSavedSearchTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        search.IsPressed = true;

        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.RunSavedSearchCommand.Execute(search);
        }

        await Task.Delay(110);
        search.IsPressed = false;
        search.IsHovered = false;
    }

    /// <summary>Raised when the pointer enters a saved-search item; sets its <c>IsHovered</c> state.</summary>
    private void OnSavedSearchPointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        search.IsHovered = true;
    }

    /// <summary>Raised when the pointer leaves a saved-search item; clears its hover and press states.</summary>
    private void OnSavedSearchPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        search.IsHovered = false;
        search.IsPressed = false;
    }

    /// <summary>
    /// Raised when a drag gesture begins on a saved-search item.
    /// Records the dragged search and stores its query string in the drag data payload.
    /// </summary>
    private void OnSavedSearchDragStarting(object? sender, DragStartingEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        _draggedSavedSearch = search;
        ClearSavedSearchInteractionStates();
        e.Data.Text = search.Query;
    }

    /// <summary>
    /// Raised when a drag enters a saved-search item.
    /// Clears all drop-target states and marks the hovered item as the current drop target.
    /// </summary>
    private void OnSavedSearchDragOver(object? sender, DragEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        ClearSavedSearchInteractionStates();
        search.IsDropTarget = true;
    }

    /// <summary>Raised when a drag leaves a saved-search item; clears its drop-target state.</summary>
    private void OnSavedSearchDragLeave(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        search.IsDropTarget = false;
    }

    /// <summary>
    /// Raised when a dragged saved-search is dropped onto another saved-search item.
    /// Delegates reordering to <see cref="ViewModels.MainViewModel.ReorderSavedSearch"/>.
    /// </summary>
    private void OnSavedSearchDrop(object? sender, DropEventArgs e)
    {
        if (_draggedSavedSearch is null)
        {
            return;
        }

        if (sender is not BindableObject { BindingContext: Models.SavedSearch targetSearch })
        {
            return;
        }

        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.ReorderSavedSearch(_draggedSavedSearch, targetSearch);
        }

        ClearSavedSearchInteractionStates();
        _draggedSavedSearch = null;
    }

    /// <summary>
    /// Resets the hover, press, and drop-target states on all saved searches.
    /// Called before setting a new interaction state to ensure only one item is highlighted at a time.
    /// </summary>
    private void ClearSavedSearchInteractionStates()
    {
        if (BindingContext is not ViewModels.MainViewModel vm)
        {
            return;
        }

        foreach (var search in vm.SavedSearches)
        {
            search.IsDropTarget = false;
            search.IsHovered = false;
            search.IsPressed = false;
        }
    }
}
