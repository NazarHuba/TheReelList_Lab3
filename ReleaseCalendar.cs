namespace TheReelLiist.Models
{
    public class ReleaseCalendar
    {
        public Guid Id { get; private set; }
        public string Title { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public int SeasonNumber { get; set; }
        public int EpisodeNumber { get; set; }
        public bool IsNotified { get; set; }
        
        public ReleaseCalendar(string title, string itemType, DateTime releaseDate)
        {
            Id = Guid.NewGuid();
            Title = title;
            ItemType = itemType;
            ReleaseDate = releaseDate;
            IsNotified = false;
            SeasonNumber = 1;
            EpisodeNumber = 1;
        }
        
        public ReleaseCalendar(string title, string itemType, DateTime releaseDate, int season, int episode)
        {
            Id = Guid.NewGuid();
            Title = title;
            ItemType = itemType;
            ReleaseDate = releaseDate;
            SeasonNumber = season;
            EpisodeNumber = episode;
            IsNotified = false;
        }
        
        public bool IsToday()
        {
            return ReleaseDate.Date == DateTime.Today;
        }
        
        public bool IsUpcoming(int days = 7)
        {
            return ReleaseDate.Date > DateTime.Today && ReleaseDate.Date <= DateTime.Today.AddDays(days);
        }
        
        public override string ToString()
        {
            string typeIcon = ItemType == "Movie" ? "🎬" : "📺";
            string episodeInfo = ItemType == "TVSeries" ? $" S{SeasonNumber}E{EpisodeNumber}" : "";
            return $"{typeIcon} {Title}{episodeInfo} - {ReleaseDate:dd.MM.yyyy}";
        }
    }
}