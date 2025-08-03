namespace Core.Entities
{
    public class BookImage : BaseEntity
    {
        public string? Description { get; set; }
        public int? PageNumber { get; set; }
        
        // Foreign Keys
        public Guid BookId { get; set; }
        public Guid ImageId { get; set; }
        
        // Navigation Properties
        public virtual Book Book { get; set; } = null!;
        public virtual Image Image { get; set; } = null!;
    }
} 