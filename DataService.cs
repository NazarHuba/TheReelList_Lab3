using TheReelLiist.Models;

namespace TheReelLiist.Services
{
    public class DataService
    {
        private List<Movie> _movies = new List<Movie>();
        private List<TVSeries> _series = new List<TVSeries>();
        private List<User> _users = new List<User>();
        private List<WatchHistory> _watchHistory = new List<WatchHistory>();

        public DataService()
        {
            _movies = new List<Movie>();
            _series = new List<TVSeries>();
            _users = new List<User>();
            _watchHistory = new List<WatchHistory>();
        }

        public void AddMovie(Movie movie)
        {
            if (IsMovieDuplicate(movie))
            {
                throw new InvalidOperationException("Фільм з такою назвою та роком вже існує");
            }
            _movies.Add(movie);
        }

        public void AddSeries(TVSeries series)
        {
            if (IsSeriesDuplicate(series))
            {
                throw new InvalidOperationException("Серіал з такою назвою та роком вже існує");
            }
            _series.Add(series);
        }

        public void AddUser(User user)
        {
            if (IsEmailExists(user.Email))
            {
                throw new InvalidOperationException("Користувач з таким email вже існує");
            }
            _users.Add(user);
        }

        public void AddWatchHistory(WatchHistory history)
        {
            _watchHistory.Add(history);
        }

        public bool RemoveMovie(Guid id)
        {
            Movie? movie = _movies.FirstOrDefault(m => m.Id == id);
            if (movie != null)
            {
                return _movies.Remove(movie);
            }
            return false;
        }

        public bool RemoveSeries(Guid id)
        {
            TVSeries? series = _series.FirstOrDefault(s => s.Id == id);
            if (series != null)
            {
                return _series.Remove(series);
            }
            return false;
        }

        public List<Movie> GetAllMovies()
        {
            return new List<Movie>(_movies);
        }

        public List<TVSeries> GetAllSeries()
        {
            return new List<TVSeries>(_series);
        }

        public List<User> GetAllUsers()
        {
            return new List<User>(_users);
        }

        public List<WatchHistory> GetWatchHistory(Guid userId)
        {
            return _watchHistory.Where(w => w.UserId == userId).ToList();
        }

        public List<object> GetAllItems()
        {
            List<object> all = new List<object>();
            all.AddRange(_movies);
            all.AddRange(_series);
            return all;
        }

        private bool IsMovieDuplicate(Movie movie)
        {
            return _movies.Any(m => m.Title == movie.Title && m.ReleaseYear == movie.ReleaseYear);
        }

        private bool IsSeriesDuplicate(TVSeries series)
        {
            return _series.Any(s => s.Title == series.Title && s.StartYear == series.StartYear);
        }

        private bool IsEmailExists(string email)
        {
            return _users.Any(u => u.Email == email);
        }

        public User? AuthenticateUser(string email, string password)
        {
            return _users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public List<Movie> SearchMovies(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAllMovies();
            }
            
            return _movies.Where(m => m.Title.ToLower().Contains(searchTerm.ToLower())).ToList();
        }

        public List<TVSeries> SearchSeries(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAllSeries();
            }
            
            return _series.Where(s => s.Title.ToLower().Contains(searchTerm.ToLower())).ToList();
        }

        public int GetTotalCount()
        {
            return _movies.Count + _series.Count;
        }

        public void ClearAllData()
        {
            _movies.Clear();
            _series.Clear();
            _users.Clear();
            _watchHistory.Clear();
        }
    }
}