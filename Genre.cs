namespace TheReelLiist.Models
{
    public class Genre
    {
        private string _name = string.Empty;
        
        public Guid Id { get; private set; }
        
        public string Name
        {
            get { return _name; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва жанру не може бути порожньою");
                _name = value; 
            }
        }
        
        public Genre(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
        }
        
        public override string ToString()
        {
            return Name;
        }
        
        public static List<Genre> GetDefaultGenres()
        {
            return new List<Genre>
            {
                new Genre("Екшн"),
                new Genre("Комедія"),
                new Genre("Драма"),
                new Genre("Жахи"),
                new Genre("Фантастика"),
                new Genre("Романтика"),
                new Genre("Трилер"),
                new Genre("Документальний"),
                new Genre("Анімація"),
                new Genre("Кримінал")
            };
        }
    }
}