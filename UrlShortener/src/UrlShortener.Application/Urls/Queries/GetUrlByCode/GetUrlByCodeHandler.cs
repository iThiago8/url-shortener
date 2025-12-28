using MediatR;
using Microsoft.AspNetCore.Http;
using UrlShortener.Application.Common.Models;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Application.Urls.Queries.GetUrlByCode
{
    internal class GetUrlByCodeHandler(
        IShortUrlRepository shortUrlRepository,
        IHttpContextAccessor httpContextAccessor
    ) : IRequestHandler<GetUrlByCodeQuery, Result<ShortUrlDto>>
    {
        public async Task<Result<ShortUrlDto>> Handle(GetUrlByCodeQuery request, CancellationToken cancellationToken)
        {
            var url = await shortUrlRepository.GetByCodeAsync(request.Code);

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
                Code = url.Code,
                CreatedAt = url.CreatedAt,
                ExpiresAt = url.ExpiresAt,
                OriginalUrl = url.OriginalUrl,
                ShortUrl = $"{ baseUrl}/{url.Code}"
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
}
