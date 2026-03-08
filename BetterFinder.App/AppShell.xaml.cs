namespace BetterFinder.App;

public partial class AppShell : Shell
{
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
