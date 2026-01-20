using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Infrastructure.Persistence.Repositories;

public class ShortUrlRepository(ApplicationDbContext context) : IShortUrlRepository
{
    public async Task<bool> CodeExistsAsync(ShortUrlCode code)
    {
        return await context.ShortUrls.AnyAsync(u => u.Code == code && u.IsActive == true);
    }

    public async Task<ShortUrl> CreateAsync(ShortUrl url)
    {
        await context.ShortUrls.AddAsync(url);
        await context.SaveChangesAsync();

        return url;
    }

    public async Task<ShortUrl?> GetByCodeAsync(ShortUrlCode code)
    {
        return await context.ShortUrls.FirstOrDefaultAsync(u => u.Code == code);
    }

    public async Task<ShortUrl?> GetByIdAsync(Guid id)
    {
        return await context.ShortUrls.FirstOrDefaultAsync(w => w.Id == id && w.IsActive == true);
    }

    public async Task<IEnumerable<ShortUrl>?> GetAllAsync()
    {
        return await context.ShortUrls.ToListAsync();
    }

    public async Task DeleteAsync(ShortUrl shortUrl)
    {
        shortUrl.Deactivate();

        context.ShortUrls.Update(shortUrl);
        await context.SaveChangesAsync();
    }
}