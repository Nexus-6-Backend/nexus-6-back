namespace Core.Entities
{
    public class Book : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PdfUrl { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int? PageCount { get; set; }
        public string? ISBN { get; set; }
        public DateTime? PublicationDate { get; set; }
        public string? CoverImageUrl { get; set; }
        
        // Navigation Properties
        public virtual ICollection<BookImage> BookImages { get; set; } = new List<BookImage>();
        public virtual ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();
    }
} 