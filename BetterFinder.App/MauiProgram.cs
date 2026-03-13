using Microsoft.Extensions.DependencyInjection;
using MauiIcons.Core;
using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App;

public static class MauiProgram
{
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
        builder.Services.AddSingleton<ViewModels.MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
