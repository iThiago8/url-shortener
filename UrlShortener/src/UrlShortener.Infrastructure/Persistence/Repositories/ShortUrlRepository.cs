using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Infrastructure.Persistence.Repositories
{
    public class ShortUrlRepository(ApplicationDbContext context) : IShortUrlRepository
    {
        public async Task<bool> CodeExistsAsync(string code)
        {
            return await context.ShortUrls.AnyAsync(u => EF.Property<string>(u, nameof(ShortUrl.Code)) == code);
        }

        public async Task<ShortUrl> CreateAsync(ShortUrl url)
        {
            await context.ShortUrls.AddAsync(url);
            await context.SaveChangesAsync();

            return url;
        }

        public async Task<ShortUrl?> GetByCodeAsync(string code)
        {
            return await context.ShortUrls.FirstOrDefaultAsync(u => EF.Property<string>(u, nameof(ShortUrl.Code)) == code);
        }

        public async Task<ShortUrl?> GetByIdAsync(Guid id)
        {
            return await context.ShortUrls.FindAsync(id);
        }
    }
}
