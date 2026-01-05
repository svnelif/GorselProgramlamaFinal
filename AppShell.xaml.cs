namespace GorselOdev3;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    public void SetFlyoutBehavior(FlyoutBehavior behavior)
    {
        this.FlyoutBehavior = behavior;
    }

    private async void Logout_Clicked(object sender, EventArgs e)
    {
        this.FlyoutBehavior = FlyoutBehavior.Disabled;
        await Shell.Current.GoToAsync("//MainPage");
    }
}