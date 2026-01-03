using MediatR;
using Microsoft.AspNetCore.Http;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Common;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Application.Urls.Queries.GetUrlByCode;

internal class GetUrlByCodeHandler(
    IShortUrlRepository shortUrlRepository,
    IHttpContextAccessor httpContextAccessor
) : IRequestHandler<GetUrlByCodeQuery, Result<ShortUrlDto>>
{
    public async Task<Result<ShortUrlDto>> Handle(GetUrlByCodeQuery request, CancellationToken cancellationToken)
    {
        var shortUrlCode = ShortUrlCode.Create(request.Code);

        if (!shortUrlCode.IsSuccess)
            return Result<ShortUrlDto>.Failure(shortUrlCode.Error);

        var url = await shortUrlRepository.GetByCodeAsync(shortUrlCode.Value);

        if (url == null)
            return Result<ShortUrlDto>.Failure("URL not found");

        if (!url.IsActive)
            return Result<ShortUrlDto>.Failure("URL is inactive.");

        if (url.IsExpired())
            return Result<ShortUrlDto>.Failure("URL has expired.");

        var baseUrl = GetBaseUrl();

        var dto = new ShortUrlDto
        {
            Id = url.Id,
            Code = url.Code.Value,
            CreatedAt = url.CreatedAt,
            ExpiresAt = url.ExpiresAt,
            OriginalUrl = url.OriginalUrl.Value,
            ShortUrl = $"{ baseUrl}/{url.Code.Value}"
        };

        return Result<ShortUrlDto>.Success(dto);
    }

    private string GetBaseUrl()
    {
        var request = httpContextAccessor.HttpContext?.Request;

        if (request == null)
            return "https://localhost:5001";

        return $"{request.Scheme}://{request.Host}";
    }
}