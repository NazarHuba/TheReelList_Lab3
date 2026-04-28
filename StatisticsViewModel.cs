using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class StatisticsViewModel
    {
        private MainViewModel _mainViewModel;
        
        public int TotalMoviesWatched { get; private set; }
        public int TotalSeriesWatched { get; private set; }
        public int TotalEpisodesWatched { get; private set; }
        public int TotalMinutesWatched { get; private set; }
        public double AverageRating { get; private set; }
        public Dictionary<string, int> GenreStats { get; private set; }
        
        public StatisticsViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            GenreStats = new Dictionary<string, int>();
            CalculateStatistics();
        }
        
        public void CalculateStatistics()
        {
            var watchedMovies = _mainViewModel.GetWatchedMovies();
            var watchedSeries = _mainViewModel.GetWatchedSeries();
            var seriesInProgress = _mainViewModel.GetSeriesInProgress();
            
            TotalMoviesWatched = watchedMovies.Count;
            TotalSeriesWatched = watchedSeries.Count;
            
            TotalEpisodesWatched = 0;
            foreach (var series in watchedSeries)
            {
                TotalEpisodesWatched += series.TotalSeasons * 10;
            }
            foreach (var series in seriesInProgress)
            {
                TotalEpisodesWatched += series.GetWatchedEpisodesCount();
            }
            
            TotalMinutesWatched = 0;
            foreach (var movie in watchedMovies)
            {
                TotalMinutesWatched += movie.DurationMinutes;
            }
            foreach (var series in watchedSeries)
            {
                TotalMinutesWatched += series.TotalSeasons * 10 * 50;
            }
            foreach (var series in seriesInProgress)
            {
                TotalMinutesWatched += series.GetWatchedEpisodesCount() * 50;
            }
            
            double totalRating = 0;
            int ratingCount = 0;
            foreach (var movie in watchedMovies)
            {
                totalRating += movie.Rating;
                ratingCount++;
            }
            foreach (var series in watchedSeries)
            {
                totalRating += series.Rating;
                ratingCount++;
            }
            AverageRating = ratingCount > 0 ? totalRating / ratingCount : 0;
            
            GenreStats.Clear();
            foreach (var movie in _mainViewModel.AllItems.OfType<Movie>())
            {
                foreach (var genre in movie.Genres)
                {
                    if (GenreStats.ContainsKey(genre.Name))
                        GenreStats[genre.Name]++;
                    else
                        GenreStats[genre.Name] = 1;
                }
            }
        }
        
        public void DisplayStatistics()
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("           СТАТИСТИКА ГЛЯДАЧА               ");
            Console.WriteLine("============================================\n");
            
            Console.WriteLine("📊 ЗАГАЛЬНА ІНФОРМАЦІЯ:");
            Console.WriteLine($"   Переглянуто фільмів: {TotalMoviesWatched}");
            Console.WriteLine($"   Переглянуто серіалів: {TotalSeriesWatched}");
            Console.WriteLine($"   Всього переглянуто серій: {TotalEpisodesWatched}");
            Console.WriteLine($"   Середній рейтинг: {AverageRating:F1}/10\n");
            
            int totalHours = TotalMinutesWatched / 60;
            int totalDays = totalHours / 24;
            Console.WriteLine("⏱️ ЧАС ПЕРЕГЛЯДУ:");
            Console.WriteLine($"   Всього хвилин: {TotalMinutesWatched:N0}");
            Console.WriteLine($"   Всього годин: {totalHours:N0}");
            Console.WriteLine($"   Всього днів: {totalDays:N0}\n");
            
            Console.WriteLine("🎭 ПОПУЛЯРНІ ЖАНРИ:");
            foreach (var genre in GenreStats.OrderByDescending(x => x.Value).Take(5))
            {
                Console.WriteLine($"   {genre.Key}: {genre.Value} фільмів");
            }
            
            double overallProgress = _mainViewModel.GetOverallProgress();
            Console.WriteLine($"\n📈 ЗАГАЛЬНИЙ ПРОГРЕС КОЛЕКЦІЇ: {overallProgress:F1}%");
            
            int progressBarLength = 30;
            int filledLength = (int)(progressBarLength * overallProgress / 100);
            string progressBar = new string('█', filledLength) + new string('░', progressBarLength - filledLength);
            Console.WriteLine($"   [{progressBar}]");
        }
        
        public string GetWatchedTimeString()
        {
            int totalHours = TotalMinutesWatched / 60;
            int days = totalHours / 24;
            int hours = totalHours % 24;
            
            if (days > 0)
                return $"{days} дн {hours} год";
            return $"{totalHours} год";
        }
    }
}