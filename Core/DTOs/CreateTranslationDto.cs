namespace Core.DTOs
{
    public class CreateTranslationDto
    {
        public string OriginalText { get; set; } = string.Empty;
        public string TranslatedText { get; set; } = string.Empty;
        public string SourceLanguage { get; set; } = string.Empty;
        public string TargetLanguage { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public Guid UserId { get; set; }
    }
} 