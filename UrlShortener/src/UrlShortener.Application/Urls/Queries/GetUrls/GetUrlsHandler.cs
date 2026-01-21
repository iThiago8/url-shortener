using MediatR;
using UrlShortener.Application.Interfaces;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Common;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Application.Urls.Queries.GetUrls;

internal class GetUrlsHandler(
    IShortUrlRepository shortUrlRepository,
    IUrlService urlService
) : IRequestHandler<GetUrlsQuery, Result<IEnumerable<ShortUrlDto>>>
{
    public async Task<Result<IEnumerable<ShortUrlDto>>> Handle(
        GetUrlsQuery request,
        CancellationToken cancellationToken)
    {
        var shortUrls = await shortUrlRepository.GetAllAsync();

        if (shortUrls == null)
            return Result<IEnumerable<ShortUrlDto>>.Failure("No URLs found");

        var baseUrl = urlService.GetBaseUrl();
        
        var dtos = shortUrls.Select(shortUrl => new ShortUrlDto
            {
                Id = shortUrl.Id,
                Code = shortUrl.Code.Value,
                OriginalUrl = shortUrl.OriginalUrl.Value,
                ShortUrl = $"{baseUrl}/{shortUrl.Code.Value}",
                CreatedAt = shortUrl.CreatedAt,
                ExpiresAt = shortUrl.ExpiresAt,
                IsActive = shortUrl.IsActive
            })
            .ToList();

        return Result<IEnumerable<ShortUrlDto>>.Success(dtos.AsEnumerable());
    }
}