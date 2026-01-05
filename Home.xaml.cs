namespace GorselOdev3;

public partial class Home : ContentPage
{
    public Home()
    {
        InitializeComponent();
    }

    private async void OnExchangeTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Exchange");
    }

    private async void OnNewsTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//News");
    }

    private async void OnWeatherTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Weather");
    }

    private async void OnTodoTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//TodoList");
    }
}