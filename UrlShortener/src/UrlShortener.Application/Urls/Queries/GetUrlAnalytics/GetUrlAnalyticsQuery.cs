using MediatR;
using UrlShortener.Application.Common.Models;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Application.Urls.Enums;

namespace UrlShortener.Application.Urls.Queries.GetUrlAnalytics
{
    public record GetUrlAnalyticsQuery(string ShortUrlCode,
        AnalyticsPeriod Period = AnalyticsPeriod.Last24Hours
    ) : IRequest<Result<UrlAnalyticsDto>>;
}
