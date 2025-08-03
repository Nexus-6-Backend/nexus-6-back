namespace Core.Entities
{
    public class Exercise : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public string ExerciseType { get; set; } = string.Empty; // Örneğin: "Vocabulary", "Grammar", "Reading"
        public TimeSpan? Duration { get; set; }
        
        // Foreign Key
        public Guid UserId { get; set; }
        
        // Navigation Property
        public virtual User User { get; set; } = null!;
    }
} 