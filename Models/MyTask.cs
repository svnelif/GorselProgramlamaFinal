namespace GorselOdev3.Models;

/// Yapılacaklar listesi için görev modeli
/// Firebase Realtime Database'de saklanır
public class MyTask
{
    public string? ID { get; set; }
    
    public string? Title { get; set; }
    
    public string? Detail { get; set; }
    
    public DateTime TaskDate { get; set; } = DateTime.Now;
    
    public TimeSpan TaskTime { get; set; } = DateTime.Now.TimeOfDay;
    
    public bool IsCompleted { get; set; } = false;
    
    public DateTime StartDate { get; set; } = DateTime.Now;

    public DateTime EndDate { get; set; } = DateTime.Now.AddDays(7);
}