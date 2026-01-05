using System.Text.Json;
using System.Globalization;
using GorselOdev3.Models;

namespace GorselOdev3;

public partial class Exchange : ContentPage
{
    // Kur verilerini çeken servis
    private readonly CurrencyService _currencyService;
    
    // Binance API için HTTP client (kripto fiyatları için)
    private readonly HttpClient _httpClient;

    public Exchange()
    {
        InitializeComponent();
        
        // Servisleri başlat
        _currencyService = new CurrencyService();
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
    }

    // Sayfa her görünür olduğunda çalışır
    // Verileri otomatik yükler
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAllData();
    }

    // Yenile butonuna tıklandığında çalışır
    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadAllData();
    }


    // Aşağı çekerek yenileme yapıldığında çalışır
    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadAllData();
        refreshView.IsRefreshing = false; // Yenileme animasyonunu kapat
    }

    // Döviz, Altın, Kripto ve BIST verilerini çeker
    private async Task LoadAllData()
    {
        // Loading overlay'i göster (kullanıcıya yükleniyor bildirimi)
        LoadingOverlay.IsVisible = true;

        try
        {
            // Servisten tüm kurları çek
            var kurlar = await _currencyService.GetAllKurlarAsync();

            // ===== DÖVİZLERİ GÖSTER =====
            // Currency modelini KurTableModel'e dönüştür ve CollectionView'a bağla
            CurrencyCollectionView.ItemsSource = kurlar.Dovizler.Select(k => new KurTableModel
            {
                Name = k.Name,
                BuyRate = k.Alis,
                SellRate = k.Satis,
                Change = ParseChange(k.Degisim),
                Arrow = GetArrow(k.Degisim),        // Yön okunu belirle
                ArrowColor = GetArrowColor(k.Degisim) // Ok rengini belirle
            }).ToList();

            // ===== ALTINLARI GÖSTER =====
            GoldCollectionView.ItemsSource = kurlar.Altinlar.Select(k => new KurTableModel
            {
                Name = k.Name,
                BuyRate = k.Alis,
                SellRate = k.Satis,
                Change = ParseChange(k.Degisim),
                Arrow = GetArrow(k.Degisim),
                ArrowColor = GetArrowColor(k.Degisim)
            }).ToList();

            // Kripto verilerini Binance API'den çek (daha güncel fiyatlar için)
            await LoadCryptoFromBinance();

            // ===== BIST 100 GÖSTER =====
            if (kurlar.Bist != null)
            {
                BistFrame.IsVisible = true;
                BistAlis.Text = kurlar.Bist.Alis.ToString("F2");
                BistSatis.Text = kurlar.Bist.Satis.ToString("F2");
                BistFark.Text = ParseChange(kurlar.Bist.Degisim);
                BistArrow.Text = GetArrow(kurlar.Bist.Degisim);
                BistArrow.TextColor = GetArrowColor(kurlar.Bist.Degisim);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"API Hatası: {ex.Message}");
            await DisplayAlert("Hata", "Veriler yüklenemedi.", "Tamam");
        }
        finally
        {
            // Her durumda loading'i gizle
            LoadingOverlay.IsVisible = false;
        }
    }

    /// <summary>
    /// Değişim string'ini temizler ve formatlar
    /// Örnek: "%1,5" -> "1.50"
    /// </summary>
    private string ParseChange(string degisim)
    {
        if (string.IsNullOrEmpty(degisim)) return "0";
        var cleaned = degisim.Replace("%", "").Replace(",", ".").Trim();
        if (double.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
            return val.ToString("F2"); // 2 ondalık basamak
        return degisim;
    }

    /// <summary>
    /// Değişime göre yön okunu belirler
    /// Pozitif: ↑, Negatif: ↓, Sıfır: →
    /// </summary>
    private string GetArrow(string degisim)
    {
        var cleaned = degisim.Replace("%", "").Replace(",", ".").Trim();
        if (double.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
        {
            if (val > 0) return "↑";  // Artış
            if (val < 0) return "↓";  // Düşüş
            return "→";               // Değişim yok
        }
        return "→";
    }

    // Değişime göre ok rengini belirler  Pozitif: Yeşil, Negatif: Kırmızı, Sıfır: Gri

    private Color GetArrowColor(string degisim)
    {
        var cleaned = degisim.Replace("%", "").Replace(",", ".").Trim();
        if (double.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
        {
            if (val > 0) return Color.FromArgb("#22C55E"); // Yeşil
            if (val < 0) return Color.FromArgb("#EF4444"); // Kırmızı
            return Colors.Gray;
        }
        return Colors.Gray;
    }


    // Kripto fiyatlarını Binance API'den çeker

    private async Task LoadCryptoFromBinance()
    {
        var cryptoList = new List<KurTableModel>();
        
        // USD/TRY kurunu al (Kripto fiyatları USD cinsinden geliyor, TL'ye çevirmemiz lazım)
        double usdTry = 38.5; // Varsayılan değer
        try
        {
            var kurlar = await _currencyService.GetAllKurlarAsync();
            var usd = kurlar.Dovizler.FirstOrDefault(d => d.Code == "USD");
            if (usd != null && usd.Alis > 0)
            {
                usdTry = usd.Alis;
            }
        }
        catch { }

        // Çekilecek kripto paralar ve görüntülenecek isimleri
        var cryptoInfo = new Dictionary<string, string>
        {
            {"BTCUSDT", "Bitcoin (BTC)"},     // BTC/USDT paritesi
            {"ETHUSDT", "Ethereum (ETH)"},
            {"BNBUSDT", "BNB"},
            {"XRPUSDT", "XRP"},
            {"SOLUSDT", "Solana (SOL)"},
            {"DOGEUSDT", "Dogecoin (DOGE)"}
        };

        // Her kripto için Binance'den veri çek
        foreach (var symbol in cryptoInfo.Keys)
        {
            try
            {
                // Binance 24 saatlik ticker API'si
                var url = $"https://api.binance.com/api/v3/ticker/24hr?symbol={symbol}";
                
                var response = await _httpClient.GetStringAsync(url);
                using var doc = JsonDocument.Parse(response);
                var root = doc.RootElement;
                
                // JSON'dan fiyat ve değişim bilgilerini al
                var priceStr = root.GetProperty("lastPrice").GetString() ?? "0";
                var changeStr = root.GetProperty("priceChangePercent").GetString() ?? "0";
                
                var priceUsd = double.Parse(priceStr, CultureInfo.InvariantCulture);
                var priceTry = priceUsd * usdTry; // USD'yi TL'ye çevir
                var change = double.Parse(changeStr, CultureInfo.InvariantCulture);
                
                cryptoList.Add(new KurTableModel
                {
                    Name = cryptoInfo[symbol],
                    BuyRate = priceTry,
                    SellRate = priceTry,
                    Change = change.ToString("F2"),
                    Arrow = change > 0 ? "↑" : (change < 0 ? "↓" : "→"),
                    ArrowColor = change > 0 ? Color.FromArgb("#22C55E") : 
                                (change < 0 ? Color.FromArgb("#EF4444") : Colors.Gray)
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Kripto hatası ({symbol}): {ex.Message}");
            }
        }

        // Verileri göster veya varsayılan değerleri kullan
        if (cryptoList.Count > 0)
        {
            CryptoCollectionView.ItemsSource = cryptoList;
        }
        else
        {
            // API'ye ulaşılamadıysa varsayılan değerler göster
            CryptoCollectionView.ItemsSource = new List<KurTableModel>
            {
                new KurTableModel { Name = "Bitcoin (BTC)", BuyRate = 3500000, SellRate = 3500000, Change = "0", Arrow = "→", ArrowColor = Colors.Gray },
                new KurTableModel { Name = "Ethereum (ETH)", BuyRate = 140000, SellRate = 140000, Change = "0", Arrow = "→", ArrowColor = Colors.Gray },
            };
        }
    }
}

// UI'da tablo satırlarını göstermek için kullanılan model
public class KurTableModel
{
    public string Name { get; set; } = "";           // Para birimi adı
    public double BuyRate { get; set; }              // Alış fiyatı
    public double SellRate { get; set; }             // Satış fiyatı
    public string Change { get; set; } = "0";        // Değişim yüzdesi
    public string Arrow { get; set; } = "↑";         // Yön oku (↑, ↓, →)
    public Color ArrowColor { get; set; } = Colors.Green; // Ok rengi
}