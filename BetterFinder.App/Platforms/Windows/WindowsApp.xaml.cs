namespace BetterFinder.App.WinUI;

/// <summary>
/// WinUI application entry point for the Windows target.
/// Inherits from <see cref="MauiWinUIApplication"/> to integrate the MAUI host
/// with the WinUI 3 application lifecycle.
/// </summary>
public partial class WindowsApp : MauiWinUIApplication
{
    /// <summary>
    /// Initializes the WinUI application and loads XAML resources.
    /// </summary>
    public WindowsApp()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Creates the MAUI application host by delegating to <see cref="MauiProgram.CreateMauiApp"/>.
    /// </summary>
    /// <returns>The fully configured <see cref="MauiApp"/>.</returns>
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
