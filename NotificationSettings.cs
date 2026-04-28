namespace TheReelLiist.Models
{
    public class NotificationSettings
    {
        public bool EnablePushNotifications { get; set; }
        public bool EnableEmailNotifications { get; set; }
        public bool NotifyOnNewEpisodes { get; set; }
        public bool NotifyOnPremieres { get; set; }
        public bool NotifyOnFriendActivity { get; set; }
        public int ReminderMinutesBefore { get; set; }
        
        public NotificationSettings()
        {
            EnablePushNotifications = true;
            EnableEmailNotifications = false;
            NotifyOnNewEpisodes = true;
            NotifyOnPremieres = true;
            NotifyOnFriendActivity = true;
            ReminderMinutesBefore = 30;
        }
        
        public void EnableAll()
        {
            EnablePushNotifications = true;
            EnableEmailNotifications = true;
            NotifyOnNewEpisodes = true;
            NotifyOnPremieres = true;
            NotifyOnFriendActivity = true;
        }
        
        public void DisableAll()
        {
            EnablePushNotifications = false;
            EnableEmailNotifications = false;
            NotifyOnNewEpisodes = false;
            NotifyOnPremieres = false;
            NotifyOnFriendActivity = false;
        }
    }
}