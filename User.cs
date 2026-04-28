namespace TheReelLiist.Models
{
    public class User
    {
        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _avatarUrl = string.Empty;
        private List<Friend> _friends = new List<Friend>();
        private List<Playlist> _playlists = new List<Playlist>();
        private List<Movie> _watchlist = new List<Movie>();
        private List<TVSeries> _seriesWatchlist = new List<TVSeries>();
        private NotificationSettings _notificationSettings = new NotificationSettings();
        
        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? LastLogin { get; set; }
        
        public string Username
        {
            get { return _username; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я користувача не може бути порожнім");
                _username = value; 
            }
        }
        
        public string Email
        {
            get { return _email; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email не може бути порожнім");
                if (!value.Contains("@"))
                    throw new ArgumentException("Некоректний email");
                _email = value; 
            }
        }
        
        public string Password
        {
            get { return _password; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Пароль не може бути порожнім");
                if (value.Length < 6)
                    throw new ArgumentException("Пароль має бути не менше 6 символів");
                _password = value; 
            }
        }
        
        public string AvatarUrl
        {
            get { return _avatarUrl; }
            set { _avatarUrl = value ?? string.Empty; }
        }
        
        public List<Friend> Friends
        {
            get { return _friends; }
            set { _friends = value ?? new List<Friend>(); }
        }
        
        public List<Playlist> Playlists
        {
            get { return _playlists; }
            set { _playlists = value ?? new List<Playlist>(); }
        }
        
        public List<Movie> Watchlist
        {
            get { return _watchlist; }
            set { _watchlist = value ?? new List<Movie>(); }
        }
        
        public List<TVSeries> SeriesWatchlist
        {
            get { return _seriesWatchlist; }
            set { _seriesWatchlist = value ?? new List<TVSeries>(); }
        }
        
        public NotificationSettings NotificationSettings
        {
            get { return _notificationSettings; }
            set { _notificationSettings = value ?? new NotificationSettings(); }
        }
        
        public User(string username, string email, string password)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            Username = username;
            Email = email;
            Password = password;
            LastLogin = DateTime.Now;
        }
        
        public void AddFriend(Friend friend)
        {
            if (!_friends.Any(f => f.UserId == friend.UserId))
            {
                _friends.Add(friend);
            }
        }
        
        public void RemoveFriend(Guid friendId)
        {
            var friend = _friends.FirstOrDefault(f => f.UserId == friendId);
            if (friend != null)
            {
                _friends.Remove(friend);
            }
        }
        
        public void AddToWatchlist(Movie movie)
        {
            if (!_watchlist.Any(m => m.Id == movie.Id))
            {
                _watchlist.Add(movie);
            }
        }
        
        public void CreatePlaylist(string name, string description)
        {
            var playlist = new Playlist(name, description, Id);
            _playlists.Add(playlist);
        }
        
        public void DisplayInfo()
        {
            Console.WriteLine($"Користувач: {Username}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Друзів: {_friends.Count}");
            Console.WriteLine($"Плейлистів: {_playlists.Count}");
            Console.WriteLine($"У списку перегляду: {_watchlist.Count} фільмів, {_seriesWatchlist.Count} серіалів");
        }
        
        public override string ToString()
        {
            return $"{Username} ({Email}) - зареєстровано: {CreatedAt:dd.MM.yyyy}";
        }
    }
}