using MediatR;
using UrlShortener.Domain.Common;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Application.Urls.Enums;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Application.Urls.Queries.GetUrlAnalytics;

internal class GetUrlAnalyticsHandler(
    IUrlClickRepository urlClickRepository,
    IShortUrlRepository shortUrlRepository
) : IRequestHandler<GetUrlAnalyticsQuery, Result<UrlAnalyticsDto>>
{
    public async Task<Result<UrlAnalyticsDto>> Handle(GetUrlAnalyticsQuery request, CancellationToken cancellationToken)
    {
        var shortUrlCode = ShortUrlCode.Create(request.ShortUrlCode);

        if (!shortUrlCode.IsSuccess)
            return Result<UrlAnalyticsDto>.Failure(shortUrlCode.Error);

        var shortUrl = await shortUrlRepository.GetByCodeAsync(shortUrlCode.Value);

        if (shortUrl == null)
            return Result<UrlAnalyticsDto>.Failure("Short URL not found");
            
        var (startDate, endDate) = CalculateDateRange(request.Period);
            
        var clicksCount = await urlClickRepository.GetClicksCount(shortUrl.Id, startDate, endDate);

        var dto = new UrlAnalyticsDto
        {
            ShortUrlCode = shortUrl.Code.Value,
            TotalClicks = clicksCount,
            Period = request.Period
        };

        return Result<UrlAnalyticsDto>.Success(dto);
    }
    private static (DateTime? startDate, DateTime endDate) CalculateDateRange(AnalyticsPeriod period)
    {
        var endDate = DateTime.UtcNow;

        DateTime? startDate = period switch
        {
            AnalyticsPeriod.Last24Hours => endDate.AddDays(-1),
            AnalyticsPeriod.Last7Days => endDate.AddDays(-7),
            AnalyticsPeriod.Last30Days => endDate.AddDays(-30),
            AnalyticsPeriod.AllTime => null,
            _ => throw new ArgumentOutOfRangeException(nameof(period), period, null)
        };

        return (startDate, endDate);
    }
}