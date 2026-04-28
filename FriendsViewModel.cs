using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class FriendsViewModel
    {
        private MainViewModel _mainViewModel;
        private List<Friend> _friends = new List<Friend>();
        
        public List<Friend> Friends
        {
            get { return _friends; }
            set { _friends = value ?? new List<Friend>(); }
        }
        
        public FriendsViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            LoadSampleFriends();
        }
        
        private void LoadSampleFriends()
        {
            _friends.Add(new Friend(Guid.NewGuid(), Guid.NewGuid(), "Олександр К."));
            _friends.Add(new Friend(Guid.NewGuid(), Guid.NewGuid(), "Марія І."));
            _friends.Add(new Friend(Guid.NewGuid(), Guid.NewGuid(), "Дмитро С."));
            
            foreach (var friend in _friends)
            {
                friend.Accept();
            }
        }
        
        public void DisplayFriends()
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("           СПИСКИ ДРУЗІВ                   ");
            Console.WriteLine("============================================\n");
            
            var acceptedFriends = _friends.Where(f => f.Status == FriendStatus.Accepted).ToList();
            var pendingFriends = _friends.Where(f => f.Status == FriendStatus.Pending).ToList();
            
            Console.WriteLine("👥 ДРУЗІ:");
            foreach (var friend in acceptedFriends)
            {
                Console.WriteLine($"   {friend}");
                Console.WriteLine($"      Зараз дивиться: {GetWhatFriendIsWatching(friend.FriendUsername)}");
            }
            
            if (pendingFriends.Any())
            {
                Console.WriteLine("\n⏳ ЗАПИТИ НА ДРУЖБУ:");
                foreach (var friend in pendingFriends)
                {
                    Console.WriteLine($"   {friend}");
                }
            }
            
            Console.WriteLine("\n============================================");
            Console.WriteLine("💡 Запрошуйте друзів, щоб ділитися враженнями!");
        }
        
        private string GetWhatFriendIsWatching(string friendName)
        {
            var random = new Random();
            string[] watching = {
                "Гра престолів (S7E4)", 
                "Останні з нас (S1E6)", 
                "Дюна: Частина друга",
                "Бетмен",
                "Дивні дива (S4E9)"
            };
            return watching[random.Next(watching.Length)];
        }
        
        public void SendFriendRequest(string friendUsername)
        {
            if (_mainViewModel.CurrentUser != null)
            {
                var newFriend = new Friend(_mainViewModel.CurrentUser.Id, Guid.NewGuid(), friendUsername);
                _friends.Add(newFriend);
                Console.WriteLine($"Запит на дружбу відправлено {friendUsername}");
            }
        }
        
        public void AcceptFriendRequest(Guid friendId)
        {
            var friend = _friends.FirstOrDefault(f => f.Id == friendId);
            if (friend != null && friend.Status == FriendStatus.Pending)
            {
                friend.Accept();
                Console.WriteLine($"Дружбу з {friend.FriendUsername} підтверджено!");
            }
        }
    }
}