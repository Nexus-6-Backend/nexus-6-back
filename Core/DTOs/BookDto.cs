namespace Core.DTOs
{
    public class BookDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PdfUrl { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int? PageCount { get; set; }
        public string? ISBN { get; set; }
        public DateTime? PublicationDate { get; set; }
        public string? CoverImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
} 