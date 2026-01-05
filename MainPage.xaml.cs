using GorselOdev3.Models;

namespace GorselOdev3;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // - IsVisible özelliği ile panel gösterme/gizleme yapılır
    private void ShowScreen(object sender, EventArgs e)
    {
        if (loginFrame.IsVisible)
        {
            // Giriş panelini gizle, Kayıt panelini göster
            loginFrame.IsVisible = false;
            registerFrame.IsVisible = true;
        }
        else
        {
            // Kayıt panelini gizle, Giriş panelini göster
            loginFrame.IsVisible = true;
            registerFrame.IsVisible = false;
        }
    }

    // Sayfa her görünür olduğunda entry'leri temizle
    protected override void OnAppearing()
    {
        base.OnAppearing();
        ClearAllFields();
    }

    // Tüm giriş alanlarını temizle ve HER ZAMAN giriş ekranını göster
    private void ClearAllFields()
    {
        // Login alanları
        l_email.Text = string.Empty;
        l_password.Text = string.Empty;
        
        // Register alanları
        r_username.Text = string.Empty;
        r_email.Text = string.Empty;
        r_password.Text = string.Empty;
        
        // HER ZAMAN giriş panelini göster (kayıt panelini gizle)
        loginFrame.IsVisible = true;
        registerFrame.IsVisible = false;
    }

    private async void RegisterClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(r_username.Text))
        {
            await DisplayAlert("Hata", "Kullanıcı adı giriniz", "Tamam");
            return;
        }
        if (string.IsNullOrWhiteSpace(r_email.Text))
        {
            await DisplayAlert("Hata", "Email giriniz", "Tamam");
            return;
        }
        if (string.IsNullOrWhiteSpace(r_password.Text) || r_password.Text.Length < 6)
        {
            await DisplayAlert("Hata", "Şifre en az 6 karakter olmalı", "Tamam");
            return;
        }

        registerIndicator.IsVisible = true;
        registerIndicator.IsRunning = true;

        // FİREBASE KAYIT İŞLEMİ
        var user = await FBService.Register(r_username.Text, r_email.Text, r_password.Text);
        
        // Yükleniyor'u kapat
        registerIndicator.IsRunning = false;
        registerIndicator.IsVisible = false;

        if (user != null)
        {
            // BAŞARILI: Flyout menüyü aktif et
            if (Application.Current?.MainPage is AppShell shell)
            {
                shell.SetFlyoutBehavior(FlyoutBehavior.Flyout);
            }

            await DisplayAlert("Başarılı", $"Hoş Geldin {user.Info.DisplayName}", "Tamam");
            
            // Alanları temizle ve giriş ekranına dön
            ClearAllFields();
            
            // Home'a git
            await Shell.Current.GoToAsync("//Home");
        }
        else
        {
            // HATA: Kayıt başarısız
            await DisplayAlert("Hata", "Kayıt Başarısız. Email formatını kontrol edin.", "Tamam");
        }
    }
    
    private async void LoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(l_email.Text))
        {
            await DisplayAlert("Hata", "Email giriniz", "Tamam");
            return;
        }
        if (string.IsNullOrWhiteSpace(l_password.Text))
        {
            await DisplayAlert("Hata", "Şifre giriniz", "Tamam");
            return;
        }

        loginIndicator.IsVisible = true;
        loginIndicator.IsRunning = true;

        var user = await FBService.Login(l_email.Text, l_password.Text);

        loginIndicator.IsRunning = false;
        loginIndicator.IsVisible = false;

        if (user != null)
        {
            // BAŞARILI GİRİŞ
            if (Application.Current?.MainPage is AppShell shell)
            {
                shell.SetFlyoutBehavior(FlyoutBehavior.Flyout);
            }

            await DisplayAlert("Başarılı", $"Hoş Geldin {user.Info.DisplayName}", "Tamam");
            
            // Alanları temizle
            ClearAllFields();
            
            // Home'a git
            await Shell.Current.GoToAsync("//Home");
        }
        else
        {
            // HATALI GİRİŞ
            await DisplayAlert("Hata", "Email veya şifre hatalı", "Tamam");
        }
    }
}