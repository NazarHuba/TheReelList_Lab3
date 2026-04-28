namespace TheReelLiist.Models
{
    public class Review
    {
        private string _content = string.Empty;
        private string _authorName = string.Empty;
        
        public Guid Id { get; private set; }
        public Guid UserId { get; set; }
        public Guid ItemId { get; set; }
        public DateTime CreatedAt { get; private set; }
        
        public int Rating { get; set; }
        
        public string Content
        {
            get { return _content; }
            set { _content = value ?? string.Empty; }
        }
        
        public string AuthorName
        {
            get { return _authorName; }
            set { _authorName = value ?? string.Empty; }
        }
        
        public Review(Guid userId, Guid itemId, int rating, string content, string authorName)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            UserId = userId;
            ItemId = itemId;
            Rating = rating;
            Content = content;
            AuthorName = authorName;
        }
        
        public override string ToString()
        {
            return $"{AuthorName} - ⭐{Rating}/10\n{Content}\n({CreatedAt:dd.MM.yyyy})";
        }
    }
}