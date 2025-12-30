using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Domain.Entities
{
    public class ShortUrl
    {
        public Guid Id { get; private set; }
        public ShortUrlCode Code { get; private set; }
        public string OriginalUrl { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        public DateTime? ExpiresAt { get; private set; }
        public bool IsActive { get; private set; }

        private ShortUrl() { }

        public static ShortUrl Create(string originalUrl, ShortUrlCode code)
        {
            if (string.IsNullOrWhiteSpace(originalUrl))
                throw new ArgumentException("URL cannot be empty");

            return new ShortUrl
            {
                Id = Guid.NewGuid(),
                Code = code,
                OriginalUrl = originalUrl,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
        }

        public void Deactivate() => IsActive = false;

        public bool IsExpired() => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
    }
}
