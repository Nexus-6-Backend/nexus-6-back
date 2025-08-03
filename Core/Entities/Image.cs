namespace Core.Entities
{
    public class Image : BaseEntity
    {
        public string Url { get; set; } = string.Empty;
        public int Type { get; set; }
        
        // Navigation Properties
        public virtual ICollection<BookImage> BookImages { get; set; } = new List<BookImage>();
    }
} 