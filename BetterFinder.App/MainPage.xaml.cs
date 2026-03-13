using MauiIcons.Core;

namespace BetterFinder.App;

public partial class MainPage : ContentPage
{
    private Models.FavoriteLocation? _draggedFavorite;
    private Models.SavedSearch? _draggedSavedSearch;

    public MainPage(ViewModels.MainViewModel viewModel)
    {
        try
        {
            InitializeComponent();
            _ = new MauiIcon();
            BindingContext = viewModel;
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

    // ── Favorites ────────────────────────────────────────────────────────────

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

    private void OnFavoritePointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        favorite.IsHovered = true;
    }

    private void OnFavoritePointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        favorite.IsHovered = false;
        favorite.IsPressed = false;
    }

    private void OnFavoriteDragOver(object? sender, DragEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        ClearFavoriteInteractionStates();
        favorite.IsDropTarget = true;
    }

    private void OnFavoriteDragLeave(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.FavoriteLocation favorite })
        {
            return;
        }

        favorite.IsDropTarget = false;
    }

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

    // ── Search toolbar ───────────────────────────────────────────────────────

    private void OnFileNameModeClicked(object? sender, EventArgs e)
    {
        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.IsFileNameSearch = true;
        }
    }

    private void OnFileContentModeClicked(object? sender, EventArgs e)
    {
        if (BindingContext is ViewModels.MainViewModel vm)
        {
            vm.IsFileNameSearch = false;
        }
    }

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

    private void OnSavedSearchPointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        search.IsHovered = true;
    }

    private void OnSavedSearchPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        search.IsHovered = false;
        search.IsPressed = false;
    }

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

    private void OnSavedSearchDragOver(object? sender, DragEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        ClearSavedSearchInteractionStates();
        search.IsDropTarget = true;
    }

    private void OnSavedSearchDragLeave(object? sender, EventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Models.SavedSearch search })
        {
            return;
        }

        search.IsDropTarget = false;
    }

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
