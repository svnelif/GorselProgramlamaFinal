using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GorselOdev3.Models;

// Döviz, Altın ve Kripto para birimi için model sınıfı
// API'den gelen verileri tutmak için kullanılır
public class Currency
{
    // Para birimi kodu (USD, EUR, BTC vb.)
    public string Code { get; set; } = "";
    
    // Para birimi adı (Amerikan Doları, Euro vb.)
    public string Name { get; set; } = "";
    
    // Emoji ikonu (🇺🇸, 🇪🇺 vb.)
    public string Icon { get; set; } = "";
    
    // Alış fiyatı
    public double Alis { get; set; }
    
    // Satış fiyatı
    public double Satis { get; set; }
    
    // Değişim oranı (örn: "+1.5" veya "-0.8")
    public string Degisim { get; set; } = "0";
    
    // Değişim pozitif mi? (Eksi işareti ile başlamıyorsa pozitif)
    public bool IsPositive => !Degisim.StartsWith("-");
    
    // Değişime göre renk (Yeşil: artış, Kırmızı: düşüş)
    public Color ChangeColor => IsPositive ? Color.FromArgb("#10B981") : Color.FromArgb("#EF4444");
}

// API'den dönen tüm kur verilerini gruplandıran sınıf

public class CurrencyResponse
{
    // Döviz kurları listesi (USD, EUR, GBP vb.)
    public List<Currency> Dovizler { get; set; } = new();
    
    // Altın fiyatları listesi (Gram, Çeyrek, Tam vb.)
    public List<Currency> Altinlar { get; set; } = new();
    
    // Kripto para listesi (BTC, ETH vb.)
    public List<Currency> Kriptolar { get; set; } = new();
    
    // BIST 100 endeksi (tek değer olduğu için liste değil)
    public Currency? Bist { get; set; }
}


// Döviz kurlarını API'den çeken servis sınıfı
public class CurrencyService
{
    // HTTP istekleri için kullanılacak client
    private readonly HttpClient _httpClient;
    
    // API adresi - Türkiye'deki güncel döviz/altın/kripto fiyatlarını verir
    private const string API_URL = "https://finans.truncgil.com/today.json";
    
    // Constructor - HttpClient'ı başlatır ve ayarları yapar
    public CurrencyService()
    {
        _httpClient = new HttpClient();
        // Bazı API'ler User-Agent header'ı ister, bot olmadığımızı belirtiyoruz
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
        // 15 saniye içinde yanıt gelmezse timeout
        _httpClient.Timeout = TimeSpan.FromSeconds(15);
    }
    
    // Tüm kur verilerini API'den çeker ve parse eder
    public async Task<CurrencyResponse> GetAllKurlarAsync()
    {
        var result = new CurrencyResponse();
        
        try
        {
            // API'den JSON verisini çek
            var response = await _httpClient.GetStringAsync(API_URL);
            
            // JSON'u parse et (Newtonsoft.Json kullanıyoruz)
            var json = JObject.Parse(response);
            
            // ===== DÖVİZ KURLARI =====
            // Çekmek istediğimiz döviz türleri ve görüntülenecek isimleri
            var dovizTurleri = new Dictionary<string, (string Name, string Icon)>
            {
                { "USD", ("Amerikan Doları", "🇺🇸") },
                { "EUR", ("Euro", "🇪🇺") },
                { "GBP", ("İngiliz Sterlini", "🇬🇧") },
                { "CHF", ("İsviçre Frangı", "🇨🇭") },
                { "CAD", ("Kanada Doları", "🇨🇦") },
                { "JPY", ("Japon Yeni", "🇯🇵") },
                { "SAR", ("Suudi Riyali", "🇸🇦") },
                { "AUD", ("Avustralya Doları", "🇦🇺") },
                { "CNY", ("Çin Yuanı", "🇨🇳") },
                { "AED", ("BAE Dirhemi", "🇦🇪") }
            };

            // Her döviz için JSON'dan veriyi çek ve listeye ekle
            foreach (var doviz in dovizTurleri)
            {
                var currency = ParseCurrency(json, doviz.Key, doviz.Value.Name, doviz.Value.Icon);
                if (currency != null && currency.Alis > 0)
                    result.Dovizler.Add(currency);
            }

            // ===== ALTIN FİYATLARI =====
            var altinTurleri = new Dictionary<string, (string Name, string Icon)>
            {
                { "gram-altin", ("Gram Altın", "🥇") },
                { "ceyrek-altin", ("Çeyrek Altın", "🪙") },
                { "yarim-altin", ("Yarım Altın", "🥇") },
                { "tam-altin", ("Tam Altın", "🏅") },
                { "cumhuriyet-altini", ("Cumhuriyet Altını", "🏅") },
                { "ata-altin", ("Ata Altın", "🏅") },
                { "22-ayar-bilezik", ("22 Ayar Bilezik", "💍") },
                { "gumus", ("Gümüş", "🥈") },
                { "ons", ("ONS Altın", "🏆") }
            };

            foreach (var altin in altinTurleri)
            {
                var currency = ParseCurrency(json, altin.Key, altin.Value.Name, altin.Value.Icon);
                if (currency != null && currency.Alis > 0)
                    result.Altinlar.Add(currency);
            }

            // ===== KRİPTO PARALAR =====
            var kriptoTurleri = new Dictionary<string, (string Name, string Icon)>
            {
                { "BTC", ("Bitcoin", "₿") },
                { "ETH", ("Ethereum", "Ξ") },
                { "XRP", ("XRP", "✕") },
                { "LTC", ("Litecoin", "Ł") }
            };

            foreach (var kripto in kriptoTurleri)
            {
                var currency = ParseCurrency(json, kripto.Key, kripto.Value.Name, kripto.Value.Icon);
                if (currency != null && currency.Alis > 0)
                    result.Kriptolar.Add(currency);
            }

            // ===== BIST 100 ENDEKSİ =====
            var bist = ParseCurrency(json, "XU100", "BIST 100", "📈");
            if (bist != null)
                result.Bist = bist;

            return result;
        }
        catch (Exception ex)
        {
            // Hata durumunda debug'a yaz ve boş sonuç döndür
            System.Diagnostics.Debug.WriteLine($"Kur çekme hatası: {ex.Message}");
            return result;
        }
    }

    // JSON'dan belirli bir para biriminin verilerini çıkarır

    private Currency? ParseCurrency(JObject json, string key, string name, string icon)
    {
        try
        {
            // Farklı büyük/küçük harf kombinasyonlarını dene
            JToken? token = json[key] ?? json[key.ToLower()] ?? json[key.ToUpper()];
            if (token == null) return null;

            // Token bir JSON objesi mi kontrol et
            if (token.Type == JTokenType.Object)
            {
                var obj = (JObject)token;
                
                // Farklı property isimlerini denemek için                                                                          (   API tutarsız olabilir)
                string? alisStr = GetPropertyValue(obj, "Alış", "Alis", "alis", "buying", "buy");
                string? satisStr = GetPropertyValue(obj, "Satış", "Satis", "satis", "selling", "sell");
                string? degisimStr = GetPropertyValue(obj, "Değişim", "Degisim", "degisim", "change", "Change");

                return new Currency
                {
                    Code = key.ToUpper().Replace("-", " "),
                    Name = name,
                    Icon = icon,
                    Alis = ParseDouble(alisStr),
                    Satis = ParseDouble(satisStr),
                    Degisim = degisimStr ?? "0"
                };
            }
            return null;
        }
        catch { return null; }
    }

    // JSON objesinden belirtilen property isimlerinden birini bulmaya çalışır
    // API'nin tutarsız olması durumunda farklı isimleri denememizi sağlar
    private string? GetPropertyValue(JObject obj, params string[] propertyNames)
    {
        foreach (var propName in propertyNames)
        {
            var value = obj[propName]?.ToString();
            if (!string.IsNullOrEmpty(value)) return value;
        }
        return null;
    }

    /// <summary>
    /// String değeri double'a çevirir
    /// Türkçe format (1.234,56) ve diğer karakterleri temizler
    /// </summary>
    private double ParseDouble(string? value)
    {
        if (string.IsNullOrEmpty(value)) return 0;
        
        // Türkçe formattan İngiliz formatına çevir ve gereksiz karakterleri temizle
        // "1.234,56" -> "1234.56"
        value = value.Replace(".", "")      // Binlik ayracını kaldır
                     .Replace(",", ".")     // Ondalık ayracını değiştir
                     .Replace(" ", "")      // Boşlukları kaldır
                     .Replace("₺", "")      // TL sembolünü kaldır
                     .Replace("%", "")      // Yüzde işaretini kaldır
                     .Replace("$", "")      // Dolar sembolünü kaldır
                     .Trim();
        
        if (double.TryParse(value, System.Globalization.NumberStyles.Any, 
            System.Globalization.CultureInfo.InvariantCulture, out double result))
            return result;
        
        return 0;
    }
}