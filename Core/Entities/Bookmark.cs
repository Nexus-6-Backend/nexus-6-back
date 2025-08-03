namespace Core.Entities
{
    public class Bookmark : BaseEntity
    {
        public int PageNumber { get; set; }
        public string? Note { get; set; }
        public DateTime LastReadDate { get; set; }
        public TimeSpan? ReadingDuration { get; set; }
        
        // Foreign Keys
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }
        
        // Navigation Properties
        public virtual User User { get; set; } = null!;
        public virtual Book Book { get; set; } = null!;
    }
} 