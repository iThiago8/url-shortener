using UrlShortener.Domain.Entities;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Domain.Interfaces;

public interface IShortUrlRepository
{
    Task<ShortUrl?> GetByCodeAsync(ShortUrlCode code);
    Task<ShortUrl?> GetByIdAsync(Guid id);
    Task<IEnumerable<ShortUrl>?> GetAllAsync();
    Task<ShortUrl> CreateAsync(ShortUrl url);
    Task<bool> CodeExistsAsync(ShortUrlCode code);
    Task DeleteAsync(ShortUrl shortUrl);
}