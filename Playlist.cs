namespace TheReelLiist.Models
{
    public class Playlist
    {
        private string _name = string.Empty;
        private string _description = string.Empty;
        private List<object> _items = new List<object>();
        
        public Guid Id { get; private set; }
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; set; }
        
        public string Name
        {
            get { return _name; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва плейлиста не може бути порожньою");
                _name = value; 
            }
        }
        
        public string Description
        {
            get { return _description; }
            set { _description = value ?? string.Empty; }
        }
        
        public List<object> Items
        {
            get { return _items; }
            set { _items = value ?? new List<object>(); }
        }
        
        public Playlist(string name, string description, Guid userId)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            Name = name;
            Description = description;
            UserId = userId;
        }
        
        public void AddItem(object item)
        {
            _items.Add(item);
            UpdatedAt = DateTime.Now;
        }
        
        public void RemoveItem(object item)
        {
            _items.Remove(item);
            UpdatedAt = DateTime.Now;
        }
        
        public int GetItemCount()
        {
            return _items.Count;
        }
        
        public override string ToString()
        {
            return $"{Name} - {GetItemCount()} елементів";
        }
    }
}