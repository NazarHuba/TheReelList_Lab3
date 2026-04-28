namespace TheReelLiist.Models
{
    public class Movie
    {
        private string _title = string.Empty;
        private int _releaseYear;
        private int _rating;
        private string _description = string.Empty;
        private string _trailerUrl = string.Empty;
        private string _posterUrl = string.Empty;
        private int _durationMinutes;
        private List<string> _actors = new List<string>();
        private List<Genre> _genres = new List<Genre>();
        private List<Review> _reviews = new List<Review>();
        private string _watchProvider = string.Empty;
        
        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public bool IsWatched { get; set; }
        public DateTime? WatchedDate { get; set; }
        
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
        
        public int ReleaseYear
        {
            get { return _releaseYear; }
            set 
            { 
                if (value < 1888)
                    throw new ArgumentException("Рік випуску не може бути менше 1888");
                _releaseYear = value; 
            }
        }
        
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
        
        public int DurationMinutes
        {
            get { return _durationMinutes; }
            set { _durationMinutes = value > 0 ? value : 0; }
        }
        
        public List<string> Actors
        {
            get { return _actors; }
            set { _actors = value ?? new List<string>(); }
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
        
        public string WatchProvider
        {
            get { return _watchProvider; }
            set { _watchProvider = value ?? string.Empty; }
        }
        
        public Movie(string title, int releaseYear)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            Title = title;
            ReleaseYear = releaseYear;
            Rating = 5;
            IsWatched = false;
        }
        
        public void UpdateRating(int newRating)
        {
            Rating = newRating;
        }
        
        public void MarkAsWatched()
        {
            IsWatched = true;
            WatchedDate = DateTime.Now;
        }
        
        public void AddReview(Review review)
        {
            _reviews.Add(review);
            double averageRating = _reviews.Average(r => r.Rating);
            Rating = (int)Math.Round(averageRating);
        }
        
        public double GetAverageReviewRating()
        {
            if (_reviews.Count == 0) return Rating;
            return _reviews.Average(r => r.Rating);
        }
        
        public override string ToString()
        {
            string watchedStatus = IsWatched ? "✓ Переглянуто" : "○ Не переглянуто";
            return $"{Title} ({ReleaseYear}) - {Rating}/10 - {watchedStatus}";
        }
    }
}