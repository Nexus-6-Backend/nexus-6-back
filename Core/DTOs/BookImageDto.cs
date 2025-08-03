namespace Core.DTOs
{
    public class BookImageDto
    {
        public Guid Id { get; set; }
        public string? Description { get; set; }
        public int? PageNumber { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid BookId { get; set; }
        public Guid ImageId { get; set; }
        
        // Navigation Properties
        public string? BookTitle { get; set; }
        public string? ImageUrl { get; set; }
    }
} 