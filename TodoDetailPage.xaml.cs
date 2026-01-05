using System;
using Microsoft.Maui.Controls;
using GorselOdev3.Models;
using GorselOdev3.Services;

namespace GorselOdev3;


public partial class TodoDetailPage : ContentPage
{
   
    private readonly FirebaseService _firebaseService;
    

    private readonly MyTask _task;
    

    // Yeni görev mi yoksa düzenleme mi?
    // true: Yeni görev ekleniyor
    // false: Mevcut görev düzenleniyor

    private readonly bool _isNewTask;

    public TodoDetailPage(MyTask task, bool isNewTask)
    {
        InitializeComponent();
        
        // Servisi başlat
        _firebaseService = new FirebaseService();
        
        // Görevi sakla
        _task = task;
        _isNewTask = isNewTask;
        
        // DATA BINDING: Görevi sayfaya bağla
        // Bu sayede Entry, DatePicker vb. otomatik olarak görev verilerini gösterir
        BindingContext = _task;

        // Sayfa başlığını ve buton metnini duruma göre ayarla
        Title = isNewTask ? "Yeni Görev" : "Görevi Düzenle";
        SaveButton.Text = isNewTask ? "➕ Görev Ekle" : "💾 Güncelle";
        
        // Silme butonu sadece düzenleme modunda görünsün
        DeleteButton.IsVisible = !isNewTask;
    }


    private async void OnSaveClicked(object sender, EventArgs e)
    {

        if (string.IsNullOrWhiteSpace(_task.Title))
        {
            // Kullanıcıya hata mesajı göster
            await DisplayAlert("Uyarı", "Lütfen görev başlığı girin", "Tamam");
            return; // İşlemi durdur
        }

        try
        {
            if (_isNewTask)
            {
                // YENİ GÖREV: Firebase'e ekle
                await _firebaseService.AddTaskAsync(_task);
                await DisplayAlert("Başarılı", "Görev eklendi!", "Tamam");
            }
            else
            {
                // GÜNCELLEME: Firebase'de güncelle
                await _firebaseService.UpdateTaskAsync(_task);
                await DisplayAlert("Başarılı", "Görev güncellendi!", "Tamam");
            }

            // Önceki sayfaya dön
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            // HATA YÖNETİMİ: Firebase hatası
            await DisplayAlert("Hata", $"Kaydedilemedi: {ex.Message}", "Tamam");
        }
    }


    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        // VALİDASYON: Silme onayı iste
        bool confirm = await DisplayAlert("Silme Onayı", 
            $"'{_task.Title}' görevi kalıcı olarak silinecek. Emin misiniz?", 
            "Evet, Sil", "İptal");

        if (confirm)
        {
            try
            {
                // Firebase'den sil
                await _firebaseService.DeleteTaskAsync(_task.ID!);
                
                // Başarı mesajı
                await DisplayAlert("Başarılı", "Görev silindi", "Tamam");
                
                // Önceki sayfaya dön (TodoList sayfasına)
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                // HATA YÖNETİMİ
                await DisplayAlert("Hata", $"Silinemedi: {ex.Message}", "Tamam");
            }
        }
    }
}