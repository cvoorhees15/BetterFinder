using Microsoft.Extensions.DependencyInjection;

namespace BetterFinder.App;

/// <summary>
/// The MAUI <see cref="Application"/> subclass for BetterFinder.
/// Resolves the singleton <see cref="MainPage"/> from the DI container and
/// presents it as the root window.
/// </summary>
public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// Initializes the application, loading XAML resources and storing the service provider
    /// for later use when the first window is created.
    /// </summary>
    /// <param name="serviceProvider">The DI service provider built by <see cref="MauiProgram"/>.</param>
    public App(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Creates the application's main window, using the DI-resolved <see cref="MainPage"/>
    /// as its root content.
    /// </summary>
    /// <param name="activationState">Platform activation state (unused).</param>
    /// <returns>A new <see cref="Window"/> whose content is the main page.</returns>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var mainPage = _serviceProvider.GetRequiredService<MainPage>();
        return new Window(mainPage);
    }
}
