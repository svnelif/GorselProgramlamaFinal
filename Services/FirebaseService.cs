using Firebase.Database;
using Firebase.Database.Query;
using GorselOdev3.Models;

namespace GorselOdev3.Services;

// Firebase Realtime Database ile iletişimi sağlayan servis
// Yapılacaklar listesi (TodoList) verilerini Firebase'de saklar
public class FirebaseService
{
    // Firebase client - veritabanı işlemleri için kullanılır
    private readonly FirebaseClient _firebase;
    
    // Firebase Realtime Database URL'si bu URL'yi Firebase Console'dan alınır
    private const string DatabaseUrl = "https://gorsel3-8b694-default-rtdb.firebaseio.com/";

    public FirebaseService()
    {
        // Firebase client'ı başlat
        _firebase = new FirebaseClient(DatabaseUrl);
    }

    // Firebase'den tüm görevleri getirir
    public async Task<List<MyTask>> GetAllTasksAsync()
    {
        try
        {
            // "tasks" düğümündeki tüm verileri çek
            var tasks = await _firebase
                .Child("tasks")     
                .OnceAsync<MyTask>(); 

            // Firebase'den gelen verileri listeye dönüştür
            return tasks.Select(item => new MyTask
            {
                ID = item.Key,              // Firebase key'i ID olarak kullan
                Title = item.Object.Title,
                Detail = item.Object.Detail,
                TaskDate = item.Object.TaskDate,
                TaskTime = item.Object.TaskTime,
                IsCompleted = item.Object.IsCompleted
            }).ToList();
        }
        catch
        {
            return new List<MyTask>();
        }
    }

    // Firebase'e yeni görev ekler
    public async Task<string> AddTaskAsync(MyTask task)
    {
        // PostAsync = Yeni veri ekle (otomatik benzersiz ID oluşturur)
        var result = await _firebase
            .Child("tasks")
            .PostAsync(task);
        
        return result.Key; 
    }

    // Firebase'deki mevcut görevi günceller
    public async Task UpdateTaskAsync(MyTask task)
    {
        // PutAsync = Mevcut veriyi güncelle
        await _firebase
            .Child("tasks")
            .Child(task.ID)  
            .PutAsync(task); 
    }

    /// Firebase'den görev siler
    public async Task DeleteTaskAsync(string taskId)
    {
        await _firebase
            .Child("tasks")
            .Child(taskId)   
            .DeleteAsync();  
    }
}
