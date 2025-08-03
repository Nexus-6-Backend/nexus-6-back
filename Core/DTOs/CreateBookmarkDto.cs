namespace Core.DTOs
{
    public class CreateBookmarkDto
    {
        public int PageNumber { get; set; }
        public string? Note { get; set; }
        public TimeSpan? ReadingDuration { get; set; }
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }
    }
} 