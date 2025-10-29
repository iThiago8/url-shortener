using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Infrastructure.Persistence.Repositories
{
    public class UrlRepository(ApplicationDbContext context) : IUrlRepository
    {
        public async Task<bool> CodeExistsAsync(string code)
        {
            return await context.ShortUrls.AnyAsync(u => u.Code == code);
        }

        public async Task<ShortUrl> CreateAsync(ShortUrl url)
        {
            await context.ShortUrls.AddAsync(url);
            await context.SaveChangesAsync();

            return url;
        }

        public async Task<ShortUrl?> GetByCodeAsync(string code)
        {
            return await context.ShortUrls.FirstOrDefaultAsync(u => u.Code == code && u.IsActive);
        }

        public async Task<ShortUrl?> GetByIdAsync(Guid id)
        {
            return await context.ShortUrls.FindAsync(id);
        }

        public async Task<UrlClick> RegisterClick(UrlClick click)
        {
            await context.UrlClicks.AddAsync(click);
            await context.SaveChangesAsync();

            return click;
        }
    }
}
