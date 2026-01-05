using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using GorselOdev3.Models;

namespace GorselOdev3.Services;

public class KurService
{
    private readonly HttpClient _httpClient;
    private const string API_URL = "https://finans.truncgil.com/today.json";
    
    public KurService()
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
        _httpClient.Timeout = TimeSpan.FromSeconds(15);
    }
    
    public async Task<CurrencyResponse> GetAllKurlarAsync()
    {
        var result = new CurrencyResponse();
        
        try
        {
            var response = await _httpClient.GetStringAsync(API_URL);
            System.Diagnostics.Debug.WriteLine($"API Response: {response.Substring(0, Math.Min(500, response.Length))}");
            
            var json = JObject.Parse(response);
            
            // Döviz Kurları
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

            foreach (var doviz in dovizTurleri)
            {
                var currency = ParseCurrency(json, doviz.Key, doviz.Value.Name, doviz.Value.Icon);
                if (currency != null && currency.Alis > 0)
                {
                    result.Dovizler.Add(currency);
                }
            }

            // Altın Fiyatları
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
                {
                    result.Altinlar.Add(currency);
                }
            }

            // Kripto Paralar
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
                {
                    result.Kriptolar.Add(currency);
                }
            }

            // BIST 100
            var bist = ParseCurrency(json, "XU100", "BIST 100", "📈");
            if (bist != null)
            {
                result.Bist = bist;
            }

            return result;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Kur çekme hatası: {ex.Message}");
            return result;
        }
    }

    private Currency? ParseCurrency(JObject json, string key, string name, string icon)
    {
        try
        {
            JToken? token = json[key] ?? json[key.ToLower()] ?? json[key.ToUpper()];

            if (token == null)
            {
                System.Diagnostics.Debug.WriteLine($"Key bulunamadı: {key}");
                return null;
            }

            if (token.Type == JTokenType.Object)
            {
                var obj = (JObject)token;
                
                string? alisStr = GetPropertyValue(obj, "Alış", "Alis", "alis", "buying", "buy");
                string? satisStr = GetPropertyValue(obj, "Satış", "Satis", "satis", "selling", "sell");
                string? degisimStr = GetPropertyValue(obj, "Değişim", "Degisim", "degisim", "change", "Change");

                System.Diagnostics.Debug.WriteLine($"{key}: Alış={alisStr}, Satış={satisStr}, Değişim={degisimStr}");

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
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Parse hatası ({key}): {ex.Message}");
            return null;
        }
    }

    private string? GetPropertyValue(JObject obj, params string[] propertyNames)
    {
        foreach (var propName in propertyNames)
        {
            var value = obj[propName]?.ToString();
            if (!string.IsNullOrEmpty(value))
                return value;
        }
        return null;
    }

    private double ParseDouble(string? value)
    {
        if (string.IsNullOrEmpty(value)) return 0;
        value = value.Replace(".", "").Replace(",", ".").Replace(" ", "").Replace("₺", "").Replace("%", "").Replace("$", "").Trim();
        if (double.TryParse(value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result))
            return result;
        return 0;
    }
}
