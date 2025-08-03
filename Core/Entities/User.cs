namespace Core.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        
        // Foreign Key
        public Guid RoleId { get; set; }
        
        // Navigation Properties
        public virtual Role Role { get; set; } = null!;
        public virtual ICollection<Translation> Translations { get; set; } = new List<Translation>();
        public virtual ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
        public virtual ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();
    }
} 