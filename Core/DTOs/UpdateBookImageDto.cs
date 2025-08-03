namespace Core.DTOs
{
    public class UpdateBookImageDto
    {
        public Guid Id { get; set; }
        public string? Description { get; set; }
        public int? PageNumber { get; set; }
    }
} 