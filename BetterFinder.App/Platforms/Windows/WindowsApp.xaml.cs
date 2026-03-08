namespace BetterFinder.App.WinUI;

public partial class WindowsApp : MauiWinUIApplication
{
    public WindowsApp()
    {
        InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
