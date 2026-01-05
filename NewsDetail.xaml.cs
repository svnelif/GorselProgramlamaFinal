namespace GorselOdev3;

public partial class NewsDetail : ContentPage
{
    private string _url;
    private string _title;

    public NewsDetail(string url, string title = "Haber")
    {
        InitializeComponent();
        _url = url;
        _title = title;
        webView.Source = url;
    }

    // Eski constructor'ı da destekle
    public NewsDetail(string url) : this(url, "Haber")
    {
    }

    private async void ShareClicked(object sender, EventArgs e)
    {
        try
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Uri = _url,
                Title = _title,
                Text = $"{_title}\n\n{_url}"
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Paylaşım yapılamadı: " + ex.Message, "Tamam");
        }
    }
}