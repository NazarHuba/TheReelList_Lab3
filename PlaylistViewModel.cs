using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class PlaylistViewModel
    {
        private MainViewModel _mainViewModel;
        private List<Playlist> _playlists = new List<Playlist>();
        
        public List<Playlist> Playlists
        {
            get { return _playlists; }
            set { _playlists = value ?? new List<Playlist>(); }
        }
        
        public PlaylistViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            LoadSamplePlaylists();
        }
        
        private void LoadSamplePlaylists()
        {
            if (_mainViewModel.CurrentUser != null)
            {
                var playlist1 = new Playlist("Кіно на вечір", "Для затишного вечора з фільмами", _mainViewModel.CurrentUser.Id);
                var playlist2 = new Playlist("Марафон серіалів", "Для вихідних", _mainViewModel.CurrentUser.Id);
                var playlist3 = new Playlist("Настрій: Меланхолія", "Глибокі та емоційні фільми", _mainViewModel.CurrentUser.Id);
                
                var movies = _mainViewModel.AllItems.OfType<Movie>().ToList();
                if (movies.Count > 0)
                {
                    playlist1.AddItem(movies[0]);
                    playlist3.AddItem(movies[0]);
                }
                if (movies.Count > 1)
                {
                    playlist1.AddItem(movies[1]);
                }
                
                var series = _mainViewModel.AllItems.OfType<TVSeries>().ToList();
                if (series.Count > 0)
                {
                    playlist2.AddItem(series[0]);
                }
                
                _playlists.Add(playlist1);
                _playlists.Add(playlist2);
                _playlists.Add(playlist3);
            }
        }
        
        public void DisplayPlaylists()
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("           МОЇ ПІДБІРКИ                    ");
            Console.WriteLine("============================================\n");
            
            foreach (var playlist in _playlists)
            {
                Console.WriteLine($"📁 {playlist.Name}");
                Console.WriteLine($"   {playlist.Description}");
                Console.WriteLine($"   {playlist.GetItemCount()} елементів\n");
                
                int index = 1;
                foreach (var item in playlist.Items.Take(5))
                {
                    if (item is Movie movie)
                    {
                        Console.WriteLine($"      {index}. 🎬 {movie.Title} ({movie.ReleaseYear})");
                    }
                    else if (item is TVSeries series)
                    {
                        Console.WriteLine($"      {index}. 📺 {series.Title} ({series.GetYearRange()})");
                    }
                    index++;
                }
                
                if (playlist.Items.Count > 5)
                {
                    Console.WriteLine($"      ... та ще {playlist.Items.Count - 5}");
                }
                Console.WriteLine();
            }
            
            Console.WriteLine("============================================");
            Console.WriteLine("➕ Створіть нову підбірку, щоб організувати контент!");
        }
        
        public Playlist CreatePlaylist(string name, string description)
        {
            if (_mainViewModel.CurrentUser != null)
            {
                var playlist = new Playlist(name, description, _mainViewModel.CurrentUser.Id);
                _playlists.Add(playlist);
                return playlist;
            }
            return null;
        }
        
        public void AddToPlaylist(Playlist playlist, object item)
        {
            playlist.AddItem(item);
            Console.WriteLine($"Додано до підбірки \"{playlist.Name}\"");
        }
        
        public void RemoveFromPlaylist(Playlist playlist, object item)
        {
            playlist.RemoveItem(item);
            Console.WriteLine($"Видалено з підбірки \"{playlist.Name}\"");
        }
        
        public List<Playlist> GetPlaylistsForMovie(Movie movie)
        {
            return _playlists.Where(p => p.Items.Contains(movie)).ToList();
        }
    }
}