using System.Text.Json;
using Microsoft.Maui.Controls.Shapes;

namespace GorselOdev3;

// MGM (Meteoroloji Genel Müdürlüğü) API'sinden şehir bazlı hava durumu gösterir
// Şehirler JSON dosyasına kaydedilir, uygulama kapatılsa bile kalır
public partial class Weather : ContentPage
{
    // Eklenen şehirlerin listesi
    private List<string> sehirler = new List<string>();
    
    // JSON dosyasının kaydedileceği yol
    private string jsonFilePath;

    public Weather()
    {
        InitializeComponent();
        
        // JSON dosya yolunu belirle
        // FileSystem.AppDataDirectory = Uygulamaya özel veri klasörü
        jsonFilePath = System.IO.Path.Combine(FileSystem.AppDataDirectory, "sehirler.json");
        
        // Debug için dosya yolunu göster
        System.Diagnostics.Debug.WriteLine($"📁 JSON Dosya Yolu: {jsonFilePath}");
        
        // Daha önce kaydedilmiş şehirleri yükle
        LoadSehirlerFromJson();
    }

    // "Ekle" butonuna tıklandığında çalışır ve yeni şehri listeye ekler
    private void Button_Clicked(object sender, EventArgs e)
    {
        string? sehir = textBox.Text?.Trim();

        // Boş kontrol
        if (string.IsNullOrEmpty(sehir))
        {
            DisplayAlert("Uyarı", "Lütfen şehir adı girin", "Tamam");
            return;
        }

        // Türkçe karakterleri ASCII'ye çevir (MGM API'si Türkçe karakter kabul etmiyor)
        sehir = sehir.ToUpper();
        sehir = sehir.Replace("Ç", "C").Replace("ç", "C");
        sehir = sehir.Replace("Ğ", "G").Replace("ğ", "G");
        sehir = sehir.Replace("I", "I").Replace("ı", "I");
        sehir = sehir.Replace("İ", "I").Replace("i", "I");
        sehir = sehir.Replace("Ö", "O").Replace("ö", "O");
        sehir = sehir.Replace("Ü", "U").Replace("ü", "U");
        sehir = sehir.Replace("Ş", "S").Replace("ş", "S");

        // Aynı şehir zaten ekliyse uyar
        if (sehirler.Contains(sehir))
        {
            DisplayAlert("Uyarı", "Bu şehir zaten ekli.", "Tamam");
            return;
        }

        // Şehri listeye ekle ve görüntüle
        sehirler.Add(sehir);
        AddCityToView(sehir);
        SaveSehirlerToJson(); // JSON'a kaydet
        
        textBox.Text = string.Empty; // Input'u temizle
        EmptyState.IsVisible = false; // "Şehir ekleyin" mesajını gizle
    }

    // Şehir kartını UI'a ekler
    // MGM'den hava durumu görselini çeker
    private void AddCityToView(string sehir)
    {
        // MGM'nin 5 günlük tahmin görseli URL'i
        string imageUrl = $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={sehir}&basla=1&bitir=5&rC=111&rZ=fff";

        // Kart tasarımı - Border kullanıyoruz (modern MAUI yaklaşımı)
        var cardBorder = new Border
        {
            BackgroundColor = Colors.White,
            StrokeShape = new RoundRectangle { CornerRadius = 16 },
            Stroke = Colors.Transparent,
            Padding = 15,
            Margin = new Thickness(0, 0, 0, 10),
            Shadow = new Shadow
            {
                Brush = Brush.Black,
                Offset = new Point(0, 2),
                Radius = 8,
                Opacity = 0.15f
            }
        };

        var mainLayout = new VerticalStackLayout { Spacing = 10 };

        // Başlık ve silme butonu için grid
        var headerGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Auto }
            }
        };

        // Şehir adı label'ı
        var cityLabel = new Label
        {
            Text = $"📍 {sehir}",
            FontSize = 20,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#333"),
            VerticalOptions = LayoutOptions.Center
        };

        // Silme butonu
        var deleteButton = new Button
        {
            Text = "🗑️",
            FontSize = 18,
            BackgroundColor = Colors.Transparent,
            TextColor = Color.FromArgb("#EF4444"),
            WidthRequest = 45,
            HeightRequest = 45,
            CornerRadius = 22
        };
        // Silme butonuna tıklama olayı - async lambda
        deleteButton.Clicked += async (s, e) => await DeleteCity(sehir, cardBorder);

        headerGrid.Add(cityLabel, 0, 0);
        headerGrid.Add(deleteButton, 1, 0);

        // MGM'den gelen hava durumu görseli
        var weatherImage = new Image
        {
            Source = imageUrl,
            HeightRequest = 180,
            Aspect = Aspect.AspectFit
        };

        mainLayout.Children.Add(headerGrid);
        mainLayout.Children.Add(weatherImage);
        cardBorder.Content = mainLayout;

        // Kartı listeye ekle (EmptyState'den önce)
        int insertIndex = imageStackLayout.Children.IndexOf(EmptyState);
        if (insertIndex >= 0)
        {
            imageStackLayout.Children.Insert(insertIndex, cardBorder);
        }
        else
        {
            imageStackLayout.Children.Add(cardBorder);
        }
    }

    // Şehri listeden ve UI'dan siler
    private async Task DeleteCity(string sehir, Border cardBorder)
    {
        // Silme onayı iste
        bool confirm = await DisplayAlert("Silme Onayı", 
            $"'{sehir}' şehrini silmek istiyor musunuz?", 
            "Evet, Sil", "İptal");

        if (confirm)
        {
            sehirler.Remove(sehir);               // Listeden sil
            imageStackLayout.Children.Remove(cardBorder); // UI'dan sil
            SaveSehirlerToJson();                 // JSON'u güncelle

            // Eğer hiç şehir kalmadıysa boş durum mesajını göster
            if (sehirler.Count == 0)
            {
                EmptyState.IsVisible = true;
            }
        }
    }

    // JSON dosyasından kaydedilmiş şehirleri yükler
    // Uygulama başladığında çağrılır
    private void LoadSehirlerFromJson()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"📂 Dosya aranıyor: {jsonFilePath}");
            
            // Dosya var mı kontrol et
            if (File.Exists(jsonFilePath))
            {
                // JSON'u oku ve deserialize et
                string json = File.ReadAllText(jsonFilePath);
                sehirler = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
                
                System.Diagnostics.Debug.WriteLine($"✅ Şehirler yüklendi: {json}");

                // Her şehir için kart oluştur
                foreach (var sehir in sehirler)
                {
                    AddCityToView(sehir);
                }

                // En az bir şehir varsa boş durum mesajını gizle
                if (sehirler.Count > 0)
                {
                    EmptyState.IsVisible = false;
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("⚠️ JSON dosyası bulunamadı, yeni oluşturulacak");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ Yükleme hatası: {ex.Message}");
        }
    }

    // Şehir listesini JSON dosyasına kaydeder
    // Her değişiklikte çağrılır (ekleme/silme)
    private void SaveSehirlerToJson()
    {
        try
        {
            // Listeyi JSON'a çevir ve dosyaya yaz
            string json = JsonSerializer.Serialize(sehirler);
            File.WriteAllText(jsonFilePath, json);
            
            System.Diagnostics.Debug.WriteLine($"✅ Şehirler kaydedildi: {json}");
            System.Diagnostics.Debug.WriteLine($"📁 Dosya yolu: {jsonFilePath}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ Kaydetme hatası: {ex.Message}");
        }
    }

    // Temizle butonuna tıklandığında text box'ı temizler
    private void OnClearTextClicked(object sender, EventArgs e)
    {
        textBox.Text = "";
    }


    // Yenile butonuna tıklandığında tüm şehirleri yeniden yükler
    private void OnWeatherRefreshClicked(object sender, EventArgs e)
    {
        // Mevcut şehirleri temizle ve yeniden yükle
        imageStackLayout.Children.Clear();
        imageStackLayout.Children.Add(EmptyState);
        
        foreach (var sehir in sehirler)
        {
            AddCityToView(sehir);
        }
        
        if (sehirler.Count > 0)
        {
            EmptyState.IsVisible = false;
        }
    }
}