namespace Core.DTOs
{
    public class UpdateBookmarkDto
    {
        public Guid Id { get; set; }
        public int PageNumber { get; set; }
        public string? Note { get; set; }
        public TimeSpan? ReadingDuration { get; set; }
    }
} 