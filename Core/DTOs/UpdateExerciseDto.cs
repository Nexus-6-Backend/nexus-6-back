namespace Core.DTOs
{
    public class UpdateExerciseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public string ExerciseType { get; set; } = string.Empty;
        public TimeSpan? Duration { get; set; }
    }
} 