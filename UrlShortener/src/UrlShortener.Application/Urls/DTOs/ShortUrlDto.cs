using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Application.Urls.DTOs;

public record ShortUrlDto
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string OriginalUrl { get; init; } = string.Empty;
    public string ShortUrl { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public bool IsActive { get; set; }
}