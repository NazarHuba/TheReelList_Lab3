using TheReelLiist.Models;

namespace TheReelLiist.Services
{
    public class NotificationService
    {
        public void SendNotification(Guid userId, string title, string message)
        {
            Console.WriteLine($"\n🔔 СПОВІЩЕННЯ ДЛЯ КОРИСТУВАЧА {userId}:");
            Console.WriteLine($"   {title}");
            Console.WriteLine($"   {message}");
            Console.WriteLine($"   Час: {DateTime.Now:HH:mm:ss}");
        }
        
        public void CheckUpcomingReleases(List<ReleaseCalendar> releases, NotificationSettings settings)
        {
            if (!settings.EnablePushNotifications) return;
            
            var today = DateTime.Today;
            var upcomingReleases = releases.Where(r => r.ReleaseDate.Date == today.AddDays(1)).ToList();
            
            foreach (var release in upcomingReleases)
            {
                if (!release.IsNotified)
                {
                    SendNotification(Guid.NewGuid(), "Новий реліз завтра!", release.ToString());
                    release.IsNotified = true;
                }
            }
        }
        
        public void SendPremiereReminder(ReleaseCalendar release, int minutesBefore)
        {
            var reminderTime = release.ReleaseDate.AddMinutes(-minutesBefore);
            if (DateTime.Now >= reminderTime && !release.IsNotified)
            {
                SendNotification(Guid.NewGuid(), "Нагадування про прем'єру!", 
                    $"\"{release.Title}\" виходить через {minutesBefore} хвилин!");
                release.IsNotified = true;
            }
        }
    }
}