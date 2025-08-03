namespace Core.DTOs
{
    public class UpdateTranslationDto
    {
        public Guid Id { get; set; }
        public string OriginalText { get; set; } = string.Empty;
        public string TranslatedText { get; set; } = string.Empty;
        public string SourceLanguage { get; set; } = string.Empty;
        public string TargetLanguage { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
} 