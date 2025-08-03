namespace Core.Entities
{
    public class Translation : BaseEntity
    {
        public string OriginalText { get; set; } = string.Empty;
        public string TranslatedText { get; set; } = string.Empty;
        public string SourceLanguage { get; set; } = string.Empty;
        public string TargetLanguage { get; set; } = string.Empty;
        public string? Notes { get; set; }
        
        // Foreign Key
        public Guid UserId { get; set; }
        
        // Navigation Property
        public virtual User User { get; set; } = null!;
    }
} 