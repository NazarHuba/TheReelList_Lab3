using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class SettingsViewModel
    {
        private MainViewModel _mainViewModel;
        
        public bool NotificationsEnabled { get; set; }
        public bool SoundEnabled { get; set; }
        public string Theme { get; set; } = "Dark";
        public int ReminderMinutes { get; set; }
        
        public SettingsViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            LoadSettings();
        }
        
        private void LoadSettings()
        {
            if (_mainViewModel.CurrentUser != null)
            {
                NotificationsEnabled = _mainViewModel.CurrentUser.NotificationSettings.EnablePushNotifications;
                SoundEnabled = true;
                ReminderMinutes = _mainViewModel.CurrentUser.NotificationSettings.ReminderMinutesBefore;
            }
            else
            {
                NotificationsEnabled = true;
                SoundEnabled = true;
                ReminderMinutes = 30;
            }
        }
        
        public void DisplaySettings()
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("           НАЛАШТУВАННЯ                    ");
            Console.WriteLine("============================================\n");
            
            Console.WriteLine("🔔 СПОВІЩЕННЯ:");
            Console.WriteLine($"   Push-сповіщення: {(NotificationsEnabled ? "✅ Увімкнено" : "❌ Вимкнено")}");
            Console.WriteLine($"   Звук: {(SoundEnabled ? "✅ Увімкнено" : "❌ Вимкнено")}");
            Console.WriteLine($"   Нагадування за {ReminderMinutes} хв до прем'єри\n");
            
            Console.WriteLine("🎨 ТЕМА ОФОРМЛЕННЯ:");
            Console.WriteLine($"   Поточна тема: {Theme}\n");
            
            if (_mainViewModel.CurrentUser != null)
            {
                Console.WriteLine("👤 ПРОФІЛЬ:");
                Console.WriteLine($"   Користувач: {_mainViewModel.CurrentUser.Username}");
                Console.WriteLine($"   Email: {_mainViewModel.CurrentUser.Email}");
                Console.WriteLine($"   Дата реєстрації: {_mainViewModel.CurrentUser.CreatedAt:dd.MM.yyyy}");
                Console.WriteLine($"   Останній вхід: {(_mainViewModel.CurrentUser.LastLogin?.ToString("dd.MM.yyyy") ?? "Невідомо")}");
            }
            
            Console.WriteLine("\n============================================");
            Console.WriteLine("📱 Налаштуйте додаток під свої вподобання!");
        }
        
        public void ToggleNotifications()
        {
            NotificationsEnabled = !NotificationsEnabled;
            if (_mainViewModel.CurrentUser != null)
            {
                _mainViewModel.CurrentUser.NotificationSettings.EnablePushNotifications = NotificationsEnabled;
            }
            Console.WriteLine($"Сповіщення {(NotificationsEnabled ? "увімкнено" : "вимкнено")}");
        }
        
        public void ToggleSound()
        {
            SoundEnabled = !SoundEnabled;
            Console.WriteLine($"Звук {(SoundEnabled ? "увімкнено" : "вимкнено")}");
        }
        
        public void SetTheme(string theme)
        {
            if (theme == "Dark" || theme == "Light")
            {
                Theme = theme;
                Console.WriteLine($"Тему змінено на {Theme}");
            }
        }
        
        public void SetReminderMinutes(int minutes)
        {
            if (minutes >= 5 && minutes <= 120)
            {
                ReminderMinutes = minutes;
                if (_mainViewModel.CurrentUser != null)
                {
                    _mainViewModel.CurrentUser.NotificationSettings.ReminderMinutesBefore = minutes;
                }
                Console.WriteLine($"Час нагадування встановлено на {minutes} хвилин");
            }
        }
    }
}