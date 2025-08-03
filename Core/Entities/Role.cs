namespace Core.Entities
{
    public class Role : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        
        // Navigation Property
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
} 