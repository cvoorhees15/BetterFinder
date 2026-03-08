namespace BetterFinder.App;

public partial class MainPage : ContentPage
{
    private Models.FavoriteLocation? _draggedFavorite;

    public MainPage(ViewModels.MainViewModel viewModel)
    {
        try
        {
            InitializeComponent();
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
}
