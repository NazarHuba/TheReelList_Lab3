namespace TheReelLiist.Models
{
    public enum FriendStatus
    {
        Pending,
        Accepted,
        Blocked
    }
    
    public class Friend
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; set; }
        public Guid FriendUserId { get; set; }
        public string FriendUsername { get; set; } = string.Empty;
        public FriendStatus Status { get; set; }
        public DateTime CreatedAt { get; private set; }
        
        public Friend(Guid userId, Guid friendUserId, string friendUsername)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            UserId = userId;
            FriendUserId = friendUserId;
            FriendUsername = friendUsername;
            Status = FriendStatus.Pending;
        }
        
        public void Accept()
        {
            Status = FriendStatus.Accepted;
        }
        
        public void Block()
        {
            Status = FriendStatus.Blocked;
        }
        
        public override string ToString()
        {
            string statusText = Status == FriendStatus.Pending ? "⏳ Очікує" :
                                Status == FriendStatus.Accepted ? "✅ Друг" : "🚫 Заблоковано";
            return $"{FriendUsername} - {statusText}";
        }
    }
}