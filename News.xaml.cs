using GorselOdev3.Models;
using System.Diagnostics;
using System.Text.Json;

namespace GorselOdev3;

// Haberler sayfası - TRT Haber RSS Feed'inden haberleri gösterir
// Kategorilere göre filtreleme ve haber paylaşma özellikleri var
public partial class News : ContentPage
{
    // Haber kategorileri listesi
    // Her kategori bir RSS feed URL'sine sahip
    List<HaberKategori> haberKategoriList = new List<HaberKategori>()
    {
        new HaberKategori(){Baslik = "Son Dakika", Link = "https://www.trthaber.com/sondakika_articles.rss"},
        new HaberKategori(){Baslik = "Gündem", Link = "https://www.trthaber.com/gundem_articles.rss"},
        new HaberKategori(){Baslik = "Türkiye", Link = "https://www.trthaber.com/turkiye_articles.rss"},
        new HaberKategori(){Baslik = "Dünya", Link = "https://www.trthaber.com/dunya_articles.rss"},
        new HaberKategori(){Baslik = "Ekonomi", Link = "https://www.trthaber.com/ekonomi_articles.rss"},
        new HaberKategori(){Baslik = "Spor", Link = "https://www.trthaber.com/spor_articles.rss"},
        new HaberKategori(){Baslik = "Yaşam", Link = "https://www.trthaber.com/yasam_articles.rss"},
        new HaberKategori(){Baslik = "Sağlık", Link = "https://www.trthaber.com/saglik_articles.rss"},
        new HaberKategori(){Baslik = "Kültür & Sanat", Link = "https://www.trthaber.com/kultur_sanat_articles.rss"},
        new HaberKategori(){Baslik = "Bilim & Teknoloji", Link = "https://www.trthaber.com/bilim_teknoloji_articles.rss"},
        new HaberKategori(){Baslik = "Güncel", Link = "https://www.trthaber.com/guncel_articles.rss"},
        new HaberKategori(){Baslik = "Eğitim", Link = "https://www.trthaber.com/egitim_articles.rss"},
        new HaberKategori(){Baslik = "İnfografik", Link = "https://www.trthaber.com/infografik_articles.rss"},
        new HaberKategori(){Baslik = "İnteraktif", Link = "https://www.trthaber.com/interaktif_articles.rss"},
        new HaberKategori(){Baslik = "Özel Haber", Link = "https://www.trthaber.com/ozel_haber_articles.rss"},
        new HaberKategori(){Baslik = "Dosya Haber", Link = "https://www.trthaber.com/dosya_haber_articles.rss"},
    };

    // Şu an seçili olan kategori
    HaberKategori selectedCategory;

    public News()
    {
        InitializeComponent();
        
        // Kategori listesini CollectionView'a bağla
        lstKategory.ItemsSource = haberKategoriList;
        
        // Varsayılan olarak ilk kategoriyi (Son Dakika) seç
        selectedCategory = haberKategoriList[0];
    }

    // Sayfa görünür olduğunda haberleri yükle
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Load();
    }

    // Yenile butonuna tıklandığında
    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await Load();
    }

    // Aşağı çekerek yenileme yapıldığında
    private async void LoadNews(object sender, EventArgs e)
    {
        await Load();
        refreshView.IsRefreshing = false;
    }

    // Seçili kategorinin haberlerini yükler
    // RSS'i JSON'a çevirip parse eder
    async Task Load()
    {
        try
        {
            // NewsService ile RSS'den haberleri al (JSON formatında)
            string jsondata = await NewsService.GetNews(selectedCategory.Link);
            
            if (!string.IsNullOrEmpty(jsondata))
            {
                // JSON'u HaberRoot objesine deserialize et
                var haberler = JsonSerializer.Deserialize<HaberRoot>(jsondata);
                
                if (haberler?.items != null)
                {
                    // Haberleri CollectionView'a bağla
                    lstNews.ItemsSource = haberler.items;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Hata: {ex.Message}");
        }
    }

    // Kategori seçildiğinde çalışır
    // Seçilen kategorinin haberlerini yükler
    private async void lstKategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstKategory.SelectedItem is HaberKategori kategori)
        {
            selectedCategory = kategori;
            await Load(); // Yeni kategorinin haberlerini yükle
        }
    }

    // Bir habere tıklandığında çalışır
    // Haber detay sayfasına yönlendirir
    private async void lstNews_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstNews.SelectedItem is Item item)
        {
            // Haber detay sayfasını aç (başlık ve URL ile)
            NewsDetail page = new NewsDetail(item.link ?? "", item.title ?? "Haber");
            await Navigation.PushAsync(page);
            lstNews.SelectedItem = null; // Seçimi temizle
        }
    }

    // Paylaş butonuna tıklandığında çalışır
    // Sistem paylaşım menüsünü açar
    private async void OnShareClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Item item)
        {
            try
            {
                // MAUI'nin Share API'sini kullan
                await Share.Default.RequestAsync(new ShareTextRequest
                {
                    Title = item.title ?? "Haber Paylaş",
                    Text = $"{item.title}\n\n{item.link}",
                    Uri = item.link
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Paylaşım hatası: {ex.Message}");
                await DisplayAlert("Hata", "Paylaşım yapılamadı", "Tamam");
            }
        }
    }

    // Haber kategorisi modeli
    public class HaberKategori
    {
        public string Baslik { get; set; } = "";  // Görüntülenecek başlık
        public string Link { get; set; } = "";    // RSS feed URL'i
    }
}