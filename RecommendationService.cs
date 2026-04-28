using TheReelLiist.Models;

namespace TheReelLiist.Services
{
    public class RecommendationService
    {
        private DataService _dataService;
        
        public RecommendationService(DataService dataService)
        {
            _dataService = dataService;
        }
        
        public List<Movie> GetRecommendations(Guid userId)
        {
            var recommendations = new List<Movie>();
            var allMovies = _dataService.GetAllMovies();
            var watchHistory = _dataService.GetWatchHistory(userId);
            
            var watchedMovieIds = watchHistory.Select(w => w.ItemId).ToHashSet();
            var unwatchedMovies = allMovies.Where(m => !watchedMovieIds.Contains(m.Id)).ToList();
            
            if (unwatchedMovies.Count > 0)
            {
                recommendations.AddRange(unwatchedMovies.Take(5));
            }
            
            return recommendations;
        }
        
        public List<TVSeries> GetTrendingSeries()
        {
            var allSeries = _dataService.GetAllSeries();
            return allSeries.OrderByDescending(s => s.Rating).Take(5).ToList();
        }
        
        public List<Movie> GetTopRatedMovies(int count = 10)
        {
            var allMovies = _dataService.GetAllMovies();
            return allMovies.OrderByDescending(m => m.Rating).Take(count).ToList();
        }
    }
}