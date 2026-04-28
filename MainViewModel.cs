using System.Collections.ObjectModel;
using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class MainViewModel
    {
        private ObservableCollection<object> _allItems = new ObservableCollection<object>();
        private ObservableCollection<object> _filteredItems = new ObservableCollection<object>();
        private string _searchText = string.Empty;
        private string _statusFilter = "Всі";
        private bool _isBusy;
        private string _errorMessage = string.Empty;
        private object? _selectedItem;
        private User? _currentUser;
        
        public DiscoveryViewModel DiscoveryVM { get; private set; }
        public LibraryViewModel LibraryVM { get; private set; }
        public StatisticsViewModel StatisticsVM { get; private set; }
        public CalendarViewModel CalendarVM { get; private set; }
        public FriendsViewModel FriendsVM { get; private set; }
        public PlaylistViewModel PlaylistVM { get; private set; }
        public SettingsViewModel SettingsVM { get; private set; }
        
        public ObservableCollection<object> AllItems 
        { 
            get { return _allItems; }
            private set { _allItems = value; }
        }
        
        public ObservableCollection<object> FilteredItems 
        { 
            get { return _filteredItems; }
            private set { _filteredItems = value; }
        }
        
        public string SearchText
        {
            get { return _searchText; }
            set 
            { 
                _searchText = value ?? string.Empty;
                ApplyFilters();
            }
        }
        
        public string StatusFilter
        {
            get { return _statusFilter; }
            set 
            { 
                _statusFilter = value ?? "Всі";
                ApplyFilters();
            }
        }
        
        public bool IsBusy
        {
            get { return _isBusy; }
            set { _isBusy = value; }
        }
        
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set { _errorMessage = value ?? string.Empty; }
        }
        
        public object? SelectedItem
        {
            get { return _selectedItem; }
            set { _selectedItem = value; }
        }
        
        public User? CurrentUser
        {
            get { return _currentUser; }
            set { _currentUser = value; }
        }
        
        public MainViewModel()
        {
            _allItems = new ObservableCollection<object>();
            _filteredItems = new ObservableCollection<object>();
            _searchText = string.Empty;
            _statusFilter = "Всі";
            
            DiscoveryVM = new DiscoveryViewModel(this);
            LibraryVM = new LibraryViewModel(this);
            StatisticsVM = new StatisticsViewModel(this);
            CalendarVM = new CalendarViewModel(this);
            FriendsVM = new FriendsViewModel(this);
            PlaylistVM = new PlaylistViewModel(this);
            SettingsVM = new SettingsViewModel(this);
            
            LoadSampleData();
        }
        
        private void LoadSampleData()
        {
            try
            {
                Movie movie1 = new Movie("Інтерстеллар", 2014);
                movie1.UpdateRating(10);
                movie1.Description = "Група дослідників вирушає через червоточину в подорож у часі та просторі.";
                movie1.DurationMinutes = 169;
                movie1.Actors = new List<string> { "Метью МакКонахі", "Енн Гетевей", "Джессіка Честейн" };
                
                Movie movie2 = new Movie("Початок", 2010);
                movie2.UpdateRating(9);
                movie2.Description = "Злодій, який викрадає секрети з підсвідомості під час сну.";
                movie2.DurationMinutes = 148;
                
                Movie movie3 = new Movie("Джокер", 2019);
                movie3.UpdateRating(9);
                movie3.IsWatched = true;
                movie3.WatchedDate = DateTime.Now.AddDays(-30);
                
                TVSeries series1 = new TVSeries("Останні з нас", 2023, "Драма", 2);
                series1.UpdateProgress(1, 4);
                series1.Rating = 9;
                series1.Description = "Після глобальної пандемії чоловік отримує завдання супроводжувати дівчинку-підлітка.";
                
                TVSeries series2 = new TVSeries("Гра престолів", 2011, "Фентезі", 8);
                series2.UpdateProgress(6, 5);
                series2.Rating = 8;
                series2.EndYear = 2019;
                series2.Status = WatchStatus.Watched;
                
                TVSeries series3 = new TVSeries("Дивні дива", 2016, "Жахи", 4);
                series3.UpdateProgress(3, 2);
                series3.Rating = 8;
                
                TVSeries series4 = new TVSeries("Ведмідь", 2022, "Комедія", 3);
                series4.Rating = 9;
                
                _allItems.Add(movie1);
                _allItems.Add(movie2);
                _allItems.Add(movie3);
                _allItems.Add(series1);
                _allItems.Add(series2);
                _allItems.Add(series3);
                _allItems.Add(series4);
                
                _currentUser = new User("MovieFan", "fan@example.com", "password123");
                
                ApplyFilters();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Помилка завантаження: {ex.Message}";
            }
        }
        
        public void ApplyFilters()
        {
            try
            {
                IsBusy = true;
                IEnumerable<object> query = _allItems;
                
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    query = query.Where(item => 
                    {
                        if (item is Movie movie)
                            return movie.Title.ToLower().Contains(SearchText.ToLower());
                        if (item is TVSeries series)
                            return series.Title.ToLower().Contains(SearchText.ToLower());
                        return false;
                    });
                }
                
                if (StatusFilter != "Всі")
                {
                    query = query.Where(item =>
                    {
                        if (item is TVSeries series)
                        {
                            if (StatusFilter == "В процесі" && series.Status == WatchStatus.InProgress)
                                return true;
                            if (StatusFilter == "Переглянуто" && series.Status == WatchStatus.Watched)
                                return true;
                            if (StatusFilter == "Заплановано" && series.Status == WatchStatus.Planned)
                                return true;
                        }
                        if (item is Movie movie)
                        {
                            if (StatusFilter == "Переглянуто" && movie.IsWatched)
                                return true;
                            if (StatusFilter == "Не переглянуто" && !movie.IsWatched)
                                return true;
                        }
                        return false;
                    });
                }
                
                _filteredItems = new ObservableCollection<object>(query);
                IsBusy = false;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Помилка фільтрації: {ex.Message}";
                IsBusy = false;
            }
        }
        
        public bool AddItem(object item)
        {
            try
            {
                IsBusy = true;
                
                if (IsDuplicate(item))
                {
                    ErrorMessage = "Помилка: Такий запис вже існує в колекції!";
                    IsBusy = false;
                    return false;
                }
                
                _allItems.Add(item);
                ApplyFilters();
                IsBusy = false;
                return true;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Помилка додавання: {ex.Message}";
                IsBusy = false;
                return false;
            }
        }
        
        private bool IsDuplicate(object newItem)
        {
            string newTitle = string.Empty;
            int? newYear = null;
            
            if (newItem is Movie newMovie)
            {
                newTitle = newMovie.Title;
                newYear = newMovie.ReleaseYear;
            }
            else if (newItem is TVSeries newSeries)
            {
                newTitle = newSeries.Title;
                newYear = newSeries.StartYear;
            }
            
            foreach (object existing in _allItems)
            {
                string existingTitle = string.Empty;
                int? existingYear = null;
                
                if (existing is Movie existingMovie)
                {
                    existingTitle = existingMovie.Title;
                    existingYear = existingMovie.ReleaseYear;
                }
                else if (existing is TVSeries existingSeries)
                {
                    existingTitle = existingSeries.Title;
                    existingYear = existingSeries.StartYear;
                }
                
                if (newTitle == existingTitle && newYear == existingYear)
                {
                    return true;
                }
            }
            return false;
        }
        
        public bool DeleteItem(object item)
        {
            try
            {
                IsBusy = true;
                _allItems.Remove(item);
                ApplyFilters();
                IsBusy = false;
                return true;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Помилка видалення: {ex.Message}";
                IsBusy = false;
                return false;
            }
        }
        
        public double GetOverallProgress()
        {
            if (_allItems.Count == 0) return 0;
            
            int totalItems = _allItems.Count;
            int completedItems = 0;
            
            foreach (object item in _allItems)
            {
                if (item is Movie movie && movie.IsWatched)
                {
                    completedItems++;
                }
                else if (item is TVSeries series && series.Status == WatchStatus.Watched)
                {
                    completedItems++;
                }
            }
            
            return (double)completedItems / totalItems * 100;
        }
        
        public Dictionary<int, List<object>> GroupByYear()
        {
            Dictionary<int, List<object>> grouped = new Dictionary<int, List<object>>();
            
            foreach (object item in _filteredItems)
            {
                int year;
                if (item is Movie movie)
                {
                    year = movie.ReleaseYear;
                }
                else if (item is TVSeries series)
                {
                    year = series.StartYear;
                }
                else
                {
                    continue;
                }
                
                if (!grouped.ContainsKey(year))
                {
                    grouped[year] = new List<object>();
                }
                grouped[year].Add(item);
            }
            
            var sortedGroups = grouped.OrderByDescending(g => g.Key).ToDictionary(g => g.Key, g => g.Value);
            return sortedGroups;
        }
        
        public List<object> GetSortedByRating()
        {
            return _filteredItems.OrderByDescending(item => 
            {
                if (item is Movie movie) return movie.Rating;
                if (item is TVSeries series) return series.Rating;
                return 0;
            }).ToList();
        }
        
        public List<Movie> GetWatchedMovies()
        {
            return _allItems.OfType<Movie>().Where(m => m.IsWatched).ToList();
        }
        
        public List<Movie> GetUnwatchedMovies()
        {
            return _allItems.OfType<Movie>().Where(m => !m.IsWatched).ToList();
        }
        
        public List<TVSeries> GetSeriesInProgress()
        {
            return _allItems.OfType<TVSeries>().Where(s => s.Status == WatchStatus.InProgress).ToList();
        }
        
        public List<TVSeries> GetWatchedSeries()
        {
            return _allItems.OfType<TVSeries>().Where(s => s.Status == WatchStatus.Watched).ToList();
        }
    }
}