using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class DiscoveryViewModel
    {
        private MainViewModel _mainViewModel;
        private List<object> _recommendations = new List<object>();
        
        public List<object> Recommendations
        {
            get { return _recommendations; }
            set { _recommendations = value ?? new List<object>(); }
        }
        
        public DiscoveryViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            GenerateRecommendations();
        }
        
        public void GenerateRecommendations()
        {
            _recommendations.Clear();
            
            var allItems = _mainViewModel.AllItems.ToList();
            var watchedMovies = _mainViewModel.GetWatchedMovies();
            var watchedSeries = _mainViewModel.GetWatchedSeries();
            
            var unwatchedMovies = _mainViewModel.GetUnwatchedMovies();
            var inProgressSeries = _mainViewModel.GetSeriesInProgress();
            
            foreach (var movie in unwatchedMovies.Take(3))
            {
                _recommendations.Add(movie);
            }
            
            foreach (var series in inProgressSeries.Take(2))
            {
                _recommendations.Add(series);
            }
            
            if (_recommendations.Count == 0 && allItems.Count > 0)
            {
                _recommendations.AddRange(allItems.Take(5));
            }
        }
        
        public List<Movie> GetRecommendationsByGenre(string genreName)
        {
            var watchedGenres = _mainViewModel.GetWatchedMovies()
                .SelectMany(m => m.Genres)
                .Select(g => g.Name)
                .Distinct()
                .ToList();
            
            var recommendations = _mainViewModel.GetUnwatchedMovies()
                .Where(m => m.Genres.Any(g => watchedGenres.Contains(g.Name)))
                .ToList();
            
            return recommendations;
        }
        
        public void DisplayRecommendations()
        {
            Console.WriteLine("\n🎬 РЕКОМЕНДАЦІЇ ДЛЯ ВАС 🎬\n");
            
            if (_recommendations.Count == 0)
            {
                Console.WriteLine("Немає рекомендацій. Додайте більше контенту до бібліотеки!");
                return;
            }
            
            int index = 1;
            foreach (var item in _recommendations)
            {
                if (item is Movie movie)
                {
                    Console.WriteLine($"{index}. 🎬 {movie.Title} ({movie.ReleaseYear}) - ⭐{movie.Rating}/10");
                    if (!string.IsNullOrEmpty(movie.Description))
                    {
                        Console.WriteLine($"   {movie.Description.Substring(0, Math.Min(60, movie.Description.Length))}...");
                    }
                }
                else if (item is TVSeries series)
                {
                    string statusIcon = series.Status == WatchStatus.InProgress ? "▶️" : "📺";
                    Console.WriteLine($"{index}. {statusIcon} {series.Title} ({series.GetYearRange()}) - ⭐{series.Rating}/10");
                    if (!string.IsNullOrEmpty(series.Description))
                    {
                        Console.WriteLine($"   {series.Description.Substring(0, Math.Min(60, series.Description.Length))}...");
                    }
                }
                index++;
            }
        }
    }
}