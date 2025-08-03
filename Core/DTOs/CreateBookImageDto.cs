namespace Core.DTOs
{
    public class CreateBookImageDto
    {
        public string? Description { get; set; }
        public int? PageNumber { get; set; }
        public Guid BookId { get; set; }
        public Guid ImageId { get; set; }
    }
} 