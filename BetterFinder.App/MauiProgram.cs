using Microsoft.Extensions.DependencyInjection;
using MauiIcons.Core;
using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App;

/// <summary>
/// Entry point for MAUI application configuration.
/// Registers services, configures icon libraries, and builds the <see cref="MauiApp"/> host.
/// </summary>
public static class MauiProgram
{
    /// <summary>
    /// Creates and configures the MAUI application host.
    /// Registers all singleton services (file system, search, persistence, view model, and main page)
    /// and initializes the FontAwesome Solid icon library.
    /// </summary>
    /// <returns>The fully configured <see cref="MauiApp"/> instance.</returns>
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseFontAwesomeSolidMauiIcons()
            .UseMauiIconsCore(options => options.SetDefaultFontOverride(true));

        builder.Services.AddSingleton<Services.IFileSystemService, Services.LocalFileSystemService>();
        builder.Services.AddSingleton<Services.IFavoritesStore, Services.JsonFavoritesStore>();
        builder.Services.AddSingleton<Services.ISearchService, Services.LocalSearchService>();
        builder.Services.AddSingleton<Services.ISearchQueryStore, Services.JsonSearchQueryStore>();
        builder.Services.AddSingleton<Services.IShortcutStore, Services.JsonShortcutStore>();
        builder.Services.AddSingleton<ViewModels.MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
