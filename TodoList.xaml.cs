using GorselOdev3.Models;
using GorselOdev3.Services;

namespace GorselOdev3;
public partial class TodoList : ContentPage
{

    private readonly FirebaseService _firebaseService;
    

    // Ekranda gösterilen görevlerin listesi Firebase'den çekilen veriler burada tutulur

    private List<MyTask> _tasks = new();

       public TodoList()
    {
        InitializeComponent();
        
        _firebaseService = new FirebaseService();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTasksAsync(); // Görevleri Firebase'den yükle
    }
    private async Task LoadTasksAsync()
    {
        try
        {
            // Firebase'den görevleri çek
            _tasks = await _firebaseService.GetAllTasksAsync();
            
            // CollectionView'a bağla (UI'da göster)
            TaskCollectionView.ItemsSource = _tasks;
            
            // Görev sayısını güncelle (Header'daki "X görev" yazısı)
            TaskCountLabel.Text = $"{_tasks.Count} görev";
        }
        catch (Exception ex)
        {
            // HATA YÖNETİMİ: Kullanıcıya anlaşılır mesaj göster
            await DisplayAlert("Hata", $"Görevler yüklenemedi: {ex.Message}", "Tamam");
        }
    }

    
    // Aşağı çekerek yenileme (Pull-to-Refresh)
    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadTasksAsync();
        TaskRefreshView.IsRefreshing = false; // Yenileme animasyonunu kapat
    }

    private async void OnAddTaskClicked(object sender, EventArgs e)
    {
        // Yeni boş görev oluştur
        var newTask = new MyTask();
        
        // Detay sayfasına git (isNewTask = true: Yeni görev modu)
        await Navigation.PushAsync(new TodoDetailPage(newTask, true));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        // SwipeItem'dan tıklanan görevi al
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is MyTask task)
        {
            // Detay sayfasına git (isNewTask = false: Düzenleme modu)
            await Navigation.PushAsync(new TodoDetailPage(task, false));
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is MyTask task)
        {
            // VALİDASYON: Silme onayı iste
            bool confirm = await DisplayAlert("Silme Onayı", 
                $"'{task.Title}' görevi silinsin mi?", 
                "Evet, Sil", "İptal");

            if (confirm)
            {
                try
                {
                    // Firebase'den sil
                    await _firebaseService.DeleteTaskAsync(task.ID!);
                    
                    // Listeyi yenile
                    await LoadTasksAsync();
                    
                    // Başarı mesajı
                    await DisplayAlert("Başarılı", "Görev silindi", "Tamam");
                }
                catch (Exception ex)
                {
                    // HATA YÖNETİMİ
                    await DisplayAlert("Hata", $"Silinemedi: {ex.Message}", "Tamam");
                }
            }
        }
    }


    private async void OnTaskTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is MyTask task)
        {
            // Detay sayfasına git
            await Navigation.PushAsync(new TodoDetailPage(task, false));
        }
    }

    private async void OnTaskCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.BindingContext is MyTask task)
        {
            try
            {
                // Yeni durumu kaydet
                task.IsCompleted = e.Value;
                
                // Firebase'de güncelle
                await _firebaseService.UpdateTaskAsync(task);
            }
            catch (Exception ex)
            {
                // HATA YÖNETİMİ
                await DisplayAlert("Hata", $"Güncellenemedi: {ex.Message}", "Tamam");
            }
        }
    }

    // Yenile butonuna tıklandığında görevleri yeniden yükler

    private async void OnTodoRefreshClicked(object sender, EventArgs e)
    {
        await LoadTasksAsync();
    }

    // Silme butonuna tıklandığında (görünür buton)
    // Her görevin yanındaki çöp kutusu ikonuna basıldığında çalışır
    private async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is MyTask task)
        {
            // VALİDASYON: Silme onayı iste
            bool confirm = await DisplayAlert("Silme Onayı", 
                $"'{task.Title}' görevi silinsin mi?", 
                "Evet, Sil", "İptal");

            if (confirm)
            {
                try
                {
                    // Firebase'den sil
                    await _firebaseService.DeleteTaskAsync(task.ID!);
                    
                    // Listeyi yenile
                    await LoadTasksAsync();
                    
                    // Başarı mesajı
                    await DisplayAlert("Başarılı", "Görev silindi", "Tamam");
                }
                catch (Exception ex)
                {
                    // HATA YÖNETİMİ
                    await DisplayAlert("Hata", $"Silinemedi: {ex.Message}", "Tamam");
                }
            }
        }
    }
}