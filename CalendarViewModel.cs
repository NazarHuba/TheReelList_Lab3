using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class CalendarViewModel
    {
        private MainViewModel _mainViewModel;
        private List<ReleaseCalendar> _upcomingReleases = new List<ReleaseCalendar>();
        
        public List<ReleaseCalendar> UpcomingReleases
        {
            get { return _upcomingReleases; }
            set { _upcomingReleases = value ?? new List<ReleaseCalendar>(); }
        }
        
        public CalendarViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            GenerateCalendar();
        }
        
        public void GenerateCalendar()
        {
            _upcomingReleases.Clear();
            
            var today = DateTime.Today;
            
            _upcomingReleases.Add(new ReleaseCalendar("Дюна: Частина друга", "Movie", today.AddDays(5)));
            _upcomingReleases.Add(new ReleaseCalendar("Бетмен 2", "Movie", today.AddDays(12)));
            _upcomingReleases.Add(new ReleaseCalendar("Останні з нас - Сезон 2", "TVSeries", today.AddDays(3), 2, 1));
            _upcomingReleases.Add(new ReleaseCalendar("Дім Дракона - Сезон 3", "TVSeries", today.AddDays(8), 3, 1));
            _upcomingReleases.Add(new ReleaseCalendar("Володар перснів: Війна Рогіррімів", "Movie", today.AddDays(20)));
            _upcomingReleases.Add(new ReleaseCalendar("Мандалорець - Сезон 4", "TVSeries", today.AddDays(15), 4, 1));
        }
        
        public void DisplayCalendar()
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("           КАЛЕНДАР РЕЛІЗІВ               ");
            Console.WriteLine("============================================\n");
            
            var todayReleases = _upcomingReleases.Where(r => r.IsToday()).ToList();
            var upcomingReleases = _upcomingReleases.Where(r => r.IsUpcoming(14)).ToList();
            var laterReleases = _upcomingReleases.Where(r => !r.IsToday() && !r.IsUpcoming(14)).ToList();
            
            if (todayReleases.Any())
            {
                Console.WriteLine("🔴 СЬОГОДНІ:");
                foreach (var release in todayReleases)
                {
                    Console.WriteLine($"   {release}");
                }
                Console.WriteLine();
            }
            
            if (upcomingReleases.Any())
            {
                Console.WriteLine("📅 НАЙБЛИЖЧІ РЕЛІЗИ (14 днів):");
                foreach (var release in upcomingReleases.OrderBy(r => r.ReleaseDate))
                {
                    int daysLeft = (release.ReleaseDate - DateTime.Today).Days;
                    string daysText = daysLeft == 0 ? "СЬОГОДНІ" : $"через {daysLeft} днів";
                    Console.WriteLine($"   {release} - {daysText}");
                }
                Console.WriteLine();
            }
            
            if (laterReleases.Any())
            {
                Console.WriteLine("📆 ПІЗНІШІ РЕЛІЗИ:");
                foreach (var release in laterReleases.OrderBy(r => r.ReleaseDate))
                {
                    Console.WriteLine($"   {release}");
                }
            }
            
            Console.WriteLine("\n============================================");
            Console.WriteLine("💡 Порада: Увімкніть сповіщення, щоб не пропустити прем'єри!");
        }
        
        public void AddRelease(string title, string type, DateTime date, int season = 1, int episode = 1)
        {
            var release = new ReleaseCalendar(title, type, date, season, episode);
            _upcomingReleases.Add(release);
        }
        
        public List<ReleaseCalendar> GetReleasesForMonth(int year, int month)
        {
            return _upcomingReleases
                .Where(r => r.ReleaseDate.Year == year && r.ReleaseDate.Month == month)
                .OrderBy(r => r.ReleaseDate)
                .ToList();
        }
    }
}