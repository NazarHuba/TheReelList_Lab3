namespace TheReelLiist.Models
{
    public class WatchHistory
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; set; }
        public Guid ItemId { get; set; }
        public string ItemTitle { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public DateTime WatchedAt { get; set; }
        public int DurationMinutes { get; set; }
        
        public WatchHistory(Guid userId, Guid itemId, string itemTitle, string itemType, int durationMinutes)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            ItemId = itemId;
            ItemTitle = itemTitle;
            ItemType = itemType;
            WatchedAt = DateTime.Now;
            DurationMinutes = durationMinutes;
        }
        
        public override string ToString()
        {
            return $"{WatchedAt:dd.MM.yyyy HH:mm} - {ItemTitle} ({DurationMinutes} хв)";
        }
    }
}