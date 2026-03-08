namespace BetterFinder.App;

public partial class MainPage : ContentPage
{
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
}
