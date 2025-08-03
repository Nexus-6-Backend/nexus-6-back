namespace Core.DTOs
{
    public class UpdateImageDto
    {
        public Guid Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public int Type { get; set; }
    }
} 