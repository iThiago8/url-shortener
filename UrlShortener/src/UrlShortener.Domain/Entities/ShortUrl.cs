using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrlShortener.Domain.Common;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Domain.Entities;

public class ShortUrl
{
    public Guid Id { get; private set; }
    public ShortUrlCode Code { get; private set; } = null!;
    public LongUrl OriginalUrl { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? DeactivatedAt { get; private set; }

    private ShortUrl() { }

    public static Result<ShortUrl> Create(LongUrl originalUrl, ShortUrlCode code)
    {
        if (string.IsNullOrWhiteSpace(originalUrl.Value))
            return Result<ShortUrl>.Failure("The URL cannot be empty");

        return Result<ShortUrl>.Success(
            new ShortUrl
            {
                Id = Guid.NewGuid(),
                Code = code,
                OriginalUrl = originalUrl,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            }
        );
    }

    public void Deactivate() => (DeactivatedAt, IsActive) = (DateTime.UtcNow, false);

    public bool IsExpired() => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
}