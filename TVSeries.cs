namespace TheReelLiist.Models
{
    public class TVSeries
    {
        private string _title = string.Empty;
        private int _startYear;
        private int? _endYear;
        private string _genre = string.Empty;
        private int _totalSeasons;
        private int _rating;
        private int _currentSeason;
        private int _currentEpisode;
        private string _description = string.Empty;
        private string _trailerUrl = string.Empty;
        private string _posterUrl = string.Empty;
        private List<Genre> _genres = new List<Genre>();
        private List<Review> _reviews = new List<Review>();
        private Dictionary<int, int> _episodesWatched = new Dictionary<int, int>();
        
        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        
        public string Title
        {
            get { return _title; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва не може бути порожньою");
                _title = value; 
            }
        }
        
        public int StartYear
        {
            get { return _startYear; }
            set 
            { 
                if (value < 1900)
                    throw new ArgumentException("Рік початку не може бути менше 1900");
                _startYear = value; 
            }
        }
        
        public int? EndYear
        {
            get { return _endYear; }
            set { _endYear = value; }
        }
        
        public string Genre
        {
            get { return _genre; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Жанр не може бути порожнім");
                _genre = value; 
            }
        }
        
        public int TotalSeasons
        {
            get { return _totalSeasons; }
            set 
            { 
                if (value <= 0)
                    throw new ArgumentException("Кількість сезонів має бути більше 0");
                _totalSeasons = value; 
            }
        }
        
        public WatchStatus Status { get; set; }
        
        public int Rating
        {
            get { return _rating; }
            set 
            { 
                if (value < 1 || value > 10)
                    throw new ArgumentException("Рейтинг має бути від 1 до 10");
                _rating = value; 
            }
        }
        
        public int CurrentSeason
        {
            get { return _currentSeason; }
            set 
            { 
                if (value < 1 || value > TotalSeasons)
                    throw new ArgumentException($"Сезон має бути від 1 до {TotalSeasons}");
                _currentSeason = value; 
            }
        }
        
        public int CurrentEpisode
        {
            get { return _currentEpisode; }
            set 
            { 
                if (value < 1)
                    throw new ArgumentException("Номер серії має бути більше 0");
                _currentEpisode = value; 
            }
        }
        
        public string Description
        {
            get { return _description; }
            set { _description = value ?? string.Empty; }
        }
        
        public string TrailerUrl
        {
            get { return _trailerUrl; }
            set { _trailerUrl = value ?? string.Empty; }
        }
        
        public string PosterUrl
        {
            get { return _posterUrl; }
            set { _posterUrl = value ?? string.Empty; }
        }
        
        public List<Genre> Genres
        {
            get { return _genres; }
            set { _genres = value ?? new List<Genre>(); }
        }
        
        public List<Review> Reviews
        {
            get { return _reviews; }
            set { _reviews = value ?? new List<Review>(); }
        }
        
        public Dictionary<int, int> EpisodesWatched
        {
            get { return _episodesWatched; }
            set { _episodesWatched = value ?? new Dictionary<int, int>(); }
        }
        
        public TVSeries(string title, int startYear, string genre, int totalSeasons)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            Title = title;
            StartYear = startYear;
            Genre = genre;
            TotalSeasons = totalSeasons;
            Status = WatchStatus.Planned;
            Rating = 5;
            CurrentSeason = 1;
            CurrentEpisode = 1;
        }
        
        public void UpdateProgress(int season, int episode)
        {
            if (!_episodesWatched.ContainsKey(season))
            {
                _episodesWatched[season] = 0;
            }
            
            if (episode > _episodesWatched[season])
            {
                _episodesWatched[season] = episode;
            }
            
            CurrentSeason = season;
            CurrentEpisode = episode;
            Status = WatchStatus.InProgress;
            
            if (GetWatchedPercentage() >= 100)
            {
                Status = WatchStatus.Watched;
            }
        }
        
        public void MarkEpisodeWatched(int season, int episode)
        {
            if (!_episodesWatched.ContainsKey(season))
            {
                _episodesWatched[season] = 0;
            }
            
            if (episode > _episodesWatched[season])
            {
                _episodesWatched[season] = episode;
            }
            
            CurrentSeason = season;
            CurrentEpisode = episode;
            Status = WatchStatus.InProgress;
        }
        
        public void NextEpisode()
        {
            CurrentEpisode++;
        }
        
        public string GetProgressString()
        {
            return $"{CurrentSeason} сезон, {CurrentEpisode} серія";
        }
        
        public string GetYearRange()
        {
            if (EndYear.HasValue)
                return $"{StartYear} - {EndYear}";
            return $"{StartYear} - дотепер";
        }
        
        public double GetWatchedPercentage()
        {
            int totalEpisodes = TotalSeasons * 10;
            int watchedEpisodes = 0;
            
            if (Status == WatchStatus.Watched)
            {
                return 100.0;
            }
            
            foreach (var season in _episodesWatched)
            {
                watchedEpisodes += season.Value;
            }
            
            if (totalEpisodes == 0) return 0;
            
            return (double)watchedEpisodes / totalEpisodes * 100;
        }
        
        public int GetWatchedEpisodesCount()
        {
            int count = 0;
            foreach (var season in _episodesWatched)
            {
                count += season.Value;
            }
            return count;
        }
        
        public bool IsOverdue()
        {
            if (Status == WatchStatus.Watched) return false;
            if (EndYear.HasValue && EndYear < DateTime.Now.Year) return true;
            return false;
        }
        
        public int GetWatchStreak()
        {
            if (Status != WatchStatus.InProgress) return 0;
            
            int daysSinceLastWatch = (DateTime.Now - CreatedAt).Days;
            if (daysSinceLastWatch > 7) return 0;
            
            return GetWatchedEpisodesCount();
        }
        
        public Dictionary<int, double> GetSeasonProgress()
        {
            var progress = new Dictionary<int, double>();
            
            for (int season = 1; season <= TotalSeasons; season++)
            {
                int watched = _episodesWatched.ContainsKey(season) ? _episodesWatched[season] : 0;
                double percentage = (double)watched / 10 * 100;
                progress[season] = percentage;
            }
            
            return progress;
        }
        
        public void AddReview(Review review)
        {
            _reviews.Add(review);
            double averageRating = _reviews.Average(r => r.Rating);
            Rating = (int)Math.Round(averageRating);
        }
        
        public override string ToString()
        {
            string statusText = Status == WatchStatus.Planned ? "📅 Заплановано" :
                                Status == WatchStatus.InProgress ? $"▶️ В процесі ({GetProgressString()}) - {GetWatchedPercentage():F0}%" :
                                "✅ Переглянуто";
            
            if (IsOverdue())
            {
                statusText = "⚠️ ПРОСТРОЧЕНО!";
            }
            
            return $"{Title} ({GetYearRange()}) - {statusText} ⭐{Rating}/10";
        }
    }
}