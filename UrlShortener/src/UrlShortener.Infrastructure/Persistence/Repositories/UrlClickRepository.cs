using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Infrastructure.Persistence.Repositories;

public class UrlClickRepository(ApplicationDbContext context) : IUrlClickRepository
{
    public async Task<UrlClick> RegisterClick(UrlClick click)
    {
        await context.UrlClicks.AddAsync(click);
        await context.SaveChangesAsync();

        return click;
    }

    public async Task<int> GetClicksCount(Guid shortUrlId, DateTime? startDate, DateTime endDate)
    {
        var query = context.UrlClicks
            .Where(w => w.ShortUrlId == shortUrlId && w.ClickedAt < endDate);

        if (startDate.HasValue)
            query = query.Where(w => w.ClickedAt >= startDate.Value);

        return await query.CountAsync();
    }
}