namespace Core.DTOs
{
    public class BookmarkDto
    {
        public Guid Id { get; set; }
        public int PageNumber { get; set; }
        public string? Note { get; set; }
        public DateTime LastReadDate { get; set; }
        public TimeSpan? ReadingDuration { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }
    }
} 