using TheReelLiist.Models;
using TheReelLiist.ViewModels;

namespace TheReelLiist
{
    class Program
    {
        private static MainViewModel _mainViewModel = new MainViewModel();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            while (true)
            {
                ShowMainMenu();
                string choice = Console.ReadLine() ?? string.Empty;
                
                switch (choice)
                {
                    case "1":
                        _mainViewModel.DiscoveryVM.DisplayRecommendations();
                        break;
                    case "2":
                        _mainViewModel.LibraryVM.DisplayLibrary();
                        break;
                    case "3":
                        ShowMovieDetails();
                        break;
                    case "4":
                        ShowSeriesTracker();
                        break;
                    case "5":
                        _mainViewModel.CalendarVM.DisplayCalendar();
                        break;
                    case "6":
                        _mainViewModel.StatisticsVM.DisplayStatistics();
                        break;
                    case "7":
                        ShowReviewsAndRatings();
                        break;
                    case "8":
                        _mainViewModel.FriendsVM.DisplayFriends();
                        break;
                    case "9":
                        _mainViewModel.PlaylistVM.DisplayPlaylists();
                        break;
                    case "10":
                        _mainViewModel.SettingsVM.DisplaySettings();
                        break;
                    case "0":
                        Console.WriteLine("\nДякуємо за використання TheReelList!");
                        return;
                    default:
                        Console.WriteLine("\nНевірний вибір. Спробуйте ще раз.");
                        break;
                }
                
                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
            }
        }
        
        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("        THE REEL LIST - ГОЛОВНЕ МЕНЮ        ");
            Console.WriteLine("============================================");
            Console.WriteLine("1. 🎬 Discovery - рекомендації");
            Console.WriteLine("2. 📚 Моя бібліотека");
            Console.WriteLine("3. 🎞️ Деталі фільму/серіалу");
            Console.WriteLine("4. 📊 Трекер серій");
            Console.WriteLine("5. 📅 Календар релізів");
            Console.WriteLine("6. 📈 Статистика глядача");
            Console.WriteLine("7. ⭐ Рейтинги та відгуки");
            Console.WriteLine("8. 👥 Списки друзів");
            Console.WriteLine("9. 📁 Створення підбірок");
            Console.WriteLine("10. ⚙️ Налаштування сповіщень");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("============================================");
            Console.Write("Ваш вибір: ");
        }
        
        static void ShowMovieDetails()
        {
            Console.Clear();
            Console.WriteLine("=== ДЕТАЛІ ФІЛЬМУ/СЕРІАЛУ ===\n");
            
            var allItems = _mainViewModel.AllItems.ToList();
            
            if (allItems.Count == 0)
            {
                Console.WriteLine("Колекція порожня.");
                return;
            }
            
            for (int i = 0; i < Math.Min(10, allItems.Count); i++)
            {
                var item = allItems[i];
                if (item is Movie movie)
                {
                    Console.WriteLine($"{i + 1}. 🎬 {movie.Title} ({movie.ReleaseYear})");
                }
                else if (item is TVSeries series)
                {
                    Console.WriteLine($"{i + 1}. 📺 {series.Title} ({series.GetYearRange()})");
                }
            }
            
            Console.Write("\nВиберіть номер: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > allItems.Count)
            {
                Console.WriteLine("Невірний вибір!");
                return;
            }
            
            var selected = allItems[choice - 1];
            Console.Clear();
            
            if (selected is Movie movieDetail)
            {
                Console.WriteLine($"🎬 {movieDetail.Title} ({movieDetail.ReleaseYear})");
                Console.WriteLine($"⭐ Рейтинг: {movieDetail.Rating}/10");
                Console.WriteLine($"📝 Опис: {movieDetail.Description}");
                Console.WriteLine($"⏱️ Тривалість: {movieDetail.DurationMinutes} хв");
                Console.WriteLine($"🎭 Актори: {(movieDetail.Actors.Any() ? string.Join(", ", movieDetail.Actors) : "Немає даних")}");
                Console.WriteLine($"📺 Де подивитись: {movieDetail.WatchProvider}");
                Console.WriteLine($"✅ Статус: {(movieDetail.IsWatched ? "Переглянуто" : "Не переглянуто")}");
            }
            else if (selected is TVSeries seriesDetail)
            {
                Console.WriteLine($"📺 {seriesDetail.Title} ({seriesDetail.GetYearRange()})");
                Console.WriteLine($"⭐ Рейтинг: {seriesDetail.Rating}/10");
                Console.WriteLine($"📝 Опис: {seriesDetail.Description}");
                Console.WriteLine($"📊 Прогрес: {seriesDetail.GetProgressString()} ({seriesDetail.GetWatchedPercentage():F1}%)");
                Console.WriteLine($"🎭 Жанр: {seriesDetail.Genre}");
                
                var seasonProgress = seriesDetail.GetSeasonProgress();
                Console.WriteLine("\n📊 Прогрес по сезонах:");
                for (int s = 1; s <= seriesDetail.TotalSeasons; s++)
                {
                    int progressBarLength = 20;
                    int filledLength = (int)(progressBarLength * seasonProgress[s] / 100);
                    string bar = new string('█', filledLength) + new string('░', progressBarLength - filledLength);
                    Console.WriteLine($"   Сезон {s}: [{bar}] {seasonProgress[s]:F0}%");
                }
            }
        }
        
        static void ShowSeriesTracker()
        {
            Console.Clear();
            Console.WriteLine("=== ТРЕКЕР СЕРІЙ ===\n");
            
            var inProgressSeries = _mainViewModel.GetSeriesInProgress();
            
            if (inProgressSeries.Count == 0)
            {
                Console.WriteLine("Немає серіалів в процесі перегляду.");
                return;
            }
            
            for (int i = 0; i < inProgressSeries.Count; i++)
            {
                var series = inProgressSeries[i];
                Console.WriteLine($"{i + 1}. {series.Title} - {series.GetProgressString()} ({series.GetWatchedPercentage():F0}%)");
            }
            
            Console.Write("\nВиберіть серіал для оновлення: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > inProgressSeries.Count)
            {
                Console.WriteLine("Невірний вибір!");
                return;
            }
            
            var selected = inProgressSeries[choice - 1];
            Console.WriteLine($"\nОбрано: {selected.Title}");
            Console.WriteLine($"Поточний прогрес: {selected.GetProgressString()}");
            
            Console.Write("Введіть новий сезон: ");
            if (!int.TryParse(Console.ReadLine(), out int season)) return;
            
            Console.Write("Введіть нову серію: ");
            if (!int.TryParse(Console.ReadLine(), out int episode)) return;
            
            try
            {
                selected.UpdateProgress(season, episode);
                Console.WriteLine($"\n✅ Прогрес оновлено! Тепер: {selected.GetProgressString()}");
                Console.WriteLine($"📊 Загальний прогрес: {selected.GetWatchedPercentage():F1}%");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
        
        static void ShowReviewsAndRatings()
        {
            Console.Clear();
            Console.WriteLine("=== РЕЙТИНГИ ТА ВІДГУКИ ===\n");
            
            var sortedItems = _mainViewModel.GetSortedByRating();
            
            Console.WriteLine("🏆 ТОП-5 ЗА РЕЙТИНГОМ:\n");
            for (int i = 0; i < Math.Min(5, sortedItems.Count); i++)
            {
                var item = sortedItems[i];
                if (item is Movie movie)
                {
                    Console.WriteLine($"{i + 1}. 🎬 {movie.Title} - ⭐{movie.Rating}/10");
                }
                else if (item is TVSeries series)
                {
                    Console.WriteLine($"{i + 1}. 📺 {series.Title} - ⭐{series.Rating}/10");
                }
            }
            
            Console.WriteLine("\n💬 ОСТАННІ ВІДГУКИ:\n");
            Console.WriteLine("   Олександр: \"Інтерстеллар - шедевр! 10/10\"");
            Console.WriteLine("   Марія: \"Початок - мій улюблений фільм Нолана\"");
            Console.WriteLine("   Дмитро: \"Останні з нас - найкраща екранізація гри\"");
            
            Console.WriteLine("\n✏️ Бажаєте залишити відгук? (так/ні)");
            string answer = Console.ReadLine()?.ToLower() ?? string.Empty;
            if (answer == "так")
            {
                Console.Write("Введіть назву фільму/серіалу: ");
                string title = Console.ReadLine() ?? string.Empty;
                Console.Write("Ваш рейтинг (1-10): ");
                if (int.TryParse(Console.ReadLine(), out int rating))
                {
                    Console.Write("Ваш коментар: ");
                    string comment = Console.ReadLine() ?? string.Empty;
                    Console.WriteLine($"\n✅ Дякуємо за відгук про \"{title}\"!");
                }
            }
        }
    }
}