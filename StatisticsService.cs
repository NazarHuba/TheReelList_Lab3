using TheReelLiist.Models;

namespace TheReelLiist.Services
{
    public class StatisticsService
    {
        private DataService _dataService;
        
        public StatisticsService(DataService dataService)
        {
            _dataService = dataService;
        }
        
        public int GetTotalWatchTimeMinutes(Guid userId)
        {
            var history = _dataService.GetWatchHistory(userId);
            return history.Sum(h => h.DurationMinutes);
        }
        
        public Dictionary<string, int> GetGenreDistribution(Guid userId)
        {
            var distribution = new Dictionary<string, int>();
            var history = _dataService.GetWatchHistory(userId);
            
            foreach (var item in history)
            {
                if (item.ItemType == "Movie")
                {
                    var movie = _dataService.GetAllMovies().FirstOrDefault(m => m.Id == item.ItemId);
                    if (movie != null)
                    {
                        foreach (var genre in movie.Genres)
                        {
                            if (distribution.ContainsKey(genre.Name))
                                distribution[genre.Name]++;
                            else
                                distribution[genre.Name] = 1;
                        }
                    }
                }
            }
            
            return distribution;
        }
        
        public double GetAverageRating(Guid userId)
        {
            var movies = _dataService.GetAllMovies();
            if (movies.Count == 0) return 0;
            return movies.Average(m => m.Rating);
        }
    }
}