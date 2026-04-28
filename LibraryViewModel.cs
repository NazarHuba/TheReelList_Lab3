using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class LibraryViewModel
    {
        private MainViewModel _mainViewModel;
        
        public List<Movie> WatchedMovies { get; private set; }
        public List<Movie> WantToWatchMovies { get; private set; }
        public List<TVSeries> WatchingNow { get; private set; }
        public List<TVSeries> WatchedSeries { get; private set; }
        public List<TVSeries> PlannedSeries { get; private set; }
        
        public LibraryViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            RefreshLibrary();
        }
        
        public void RefreshLibrary()
        {
            WatchedMovies = _mainViewModel.GetWatchedMovies();
            WantToWatchMovies = _mainViewModel.GetUnwatchedMovies();
            WatchingNow = _mainViewModel.GetSeriesInProgress();
            WatchedSeries = _mainViewModel.GetWatchedSeries();
            PlannedSeries = _mainViewModel.AllItems.OfType<TVSeries>()
                .Where(s => s.Status == WatchStatus.Planned).ToList();
        }
        
        public void DisplayLibrary()
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("           МОЯ БІБЛІОТЕКА                  ");
            Console.WriteLine("============================================\n");
            
            Console.WriteLine("✅ ПЕРЕГЛЯНУТО ФІЛЬМІВ:");
            Console.WriteLine($"   {WatchedMovies.Count} фільмів\n");
            
            foreach (var movie in WatchedMovies.Take(5))
            {
                Console.WriteLine($"   • {movie.Title} ({movie.ReleaseYear}) - ⭐{movie.Rating}/10");
            }
            
            Console.WriteLine("\n🎬 ХОЧУ ПОДИВИТИСЬ:");
            Console.WriteLine($"   {WantToWatchMovies.Count} фільмів\n");
            
            foreach (var movie in WantToWatchMovies.Take(5))
            {
                Console.WriteLine($"   • {movie.Title} ({movie.ReleaseYear})");
            }
            
            Console.WriteLine("\n▶️ ДИВЛЮСЬ ЗАРАЗ (СЕРІАЛИ):");
            Console.WriteLine($"   {WatchingNow.Count} серіалів\n");
            
            foreach (var series in WatchingNow)
            {
                Console.WriteLine($"   • {series.Title} - {series.GetProgressString()} ({series.GetWatchedPercentage():F0}%)");
            }
            
            Console.WriteLine("\n✅ ПЕРЕГЛЯНУТО СЕРІАЛІВ:");
            Console.WriteLine($"   {WatchedSeries.Count} серіалів\n");
            
            foreach (var series in WatchedSeries.Take(5))
            {
                Console.WriteLine($"   • {series.Title} ({series.GetYearRange()}) - ⭐{series.Rating}/10");
            }
            
            Console.WriteLine("\n📅 ЗАПЛАНОВАНО СЕРІАЛІВ:");
            Console.WriteLine($"   {PlannedSeries.Count} серіалів\n");
            
            foreach (var series in PlannedSeries.Take(5))
            {
                Console.WriteLine($"   • {series.Title} ({series.GetYearRange()})");
            }
        }
        
        public void MarkMovieAsWatched(Movie movie)
        {
            if (!movie.IsWatched)
            {
                movie.MarkAsWatched();
                RefreshLibrary();
            }
        }
        
        public void AddToWatchlist(Movie movie)
        {
            if (_mainViewModel.CurrentUser != null)
            {
                _mainViewModel.CurrentUser.AddToWatchlist(movie);
            }
        }
    }
}