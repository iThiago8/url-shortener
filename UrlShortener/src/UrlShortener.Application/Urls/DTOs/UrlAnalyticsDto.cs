using UrlShortener.Application.Urls.Enums;

namespace UrlShortener.Application.Urls.DTOs;

public class UrlAnalyticsDto
{
    public Guid Id { get; private set; }
    public string ShortUrlCode { get; set; } = string.Empty;
    public int TotalClicks { get; set; }
    public AnalyticsPeriod Period { get; set; }
}