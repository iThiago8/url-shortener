using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrlShortener.Domain.Entities;

public class UrlClick
{
    public Guid Id { get; private set; }
    public Guid ShortUrlId { get; private set; }
    public DateTime ClickedAt { get; private set; }
    public string? Country { get; private set; }
    public string? Device { get; private set; }

    public ShortUrl ShortUrl { get; private set; } = null!;

    private UrlClick() { }
    
    public static UrlClick Create(Guid shortUrlId)
    {
        return new UrlClick
        {
            Id = Guid.NewGuid(),
            ShortUrlId = shortUrlId,
            ClickedAt = DateTime.UtcNow
        };
    }
}