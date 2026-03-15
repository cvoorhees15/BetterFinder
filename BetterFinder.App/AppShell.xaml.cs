namespace BetterFinder.App;

/// <summary>
/// The application shell that hosts the main file-explorer page.
/// Replaces the default XAML-defined shell content with the DI-resolved
/// <see cref="MainPage"/> instance so the page participates in the service container.
/// </summary>
public partial class AppShell : Shell
{
    /// <summary>
    /// Initializes the shell, clears any XAML-defined content, and injects
    /// the singleton <see cref="MainPage"/> as the sole shell content item.
    /// </summary>
    /// <param name="mainPage">The main page instance resolved from the DI container.</param>
    public AppShell(MainPage mainPage)
    {
        InitializeComponent();
        Items.Clear();
        Items.Add(new ShellContent
        {
            Title = "Explorer",
            Content = mainPage
        });
    }
}
