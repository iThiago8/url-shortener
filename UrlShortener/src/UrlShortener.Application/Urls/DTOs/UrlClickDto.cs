namespace UrlShortener.Application.Urls.DTOs
{
    public class UrlClickDto
    {
        public Guid Id { get; set; }
        public Guid ShortUrlId { get; set; }
        public string ShortUrlCode { get; set; } = string.Empty;
        public DateTime ClickedAt { get; set; }
        public string? Country { get; set; }
        public string? Device { get; set; }
    }
}
