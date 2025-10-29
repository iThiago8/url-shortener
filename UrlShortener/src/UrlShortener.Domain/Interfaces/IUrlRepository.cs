using UrlShortener.Domain.Entities;

namespace UrlShortener.Domain.Interfaces
{
    public interface IUrlRepository
    {
        Task<ShortUrl?> GetByCodeAsync(string code);
        Task<ShortUrl?> GetByIdAsync(Guid id);
        Task<ShortUrl> CreateAsync(ShortUrl url);
        Task<bool> CodeExistsAsync(string code);
        Task<UrlClick> RegisterClick(UrlClick click);
    }
}
