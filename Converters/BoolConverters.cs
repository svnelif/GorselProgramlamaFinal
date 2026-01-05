using System.Globalization;

namespace GorselOdev3.Converters;

// Boolean değeri renke dönüştürür
// Tamamlanmış görevler yeşil, tamamlanmamışlar sarı arka plan alır
public class BoolToColorConverter : IValueConverter
{
    /// Model → View dönüşümü (bool → Color)
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isCompleted)
        {
            // Tamamlandı: Açık yeşil, Tamamlanmadı: Açık sarı
            return isCompleted ? Color.FromArgb("#DCFCE7") : Color.FromArgb("#FEF3C7");
        }
        return Color.FromArgb("#F3F4F6"); // Varsayılan: Açık gri
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

// Boolean değeri ikona dönüştürür
// Tamamlanmış: ✓ işareti, Tamamlanmamış: ⏳ kum saati
public class BoolToIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isCompleted)
        {
            return isCompleted ? "✓" : "⏳";
        }
        return "•";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
