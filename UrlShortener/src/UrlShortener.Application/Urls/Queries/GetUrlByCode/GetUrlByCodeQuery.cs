using MediatR;
using UrlShortener.Application.Common.Models;
using UrlShortener.Application.Urls.DTOs;

namespace UrlShortener.Application.Urls.Queries.GetUrlByCode
{
    public record GetUrlByCodeQuery(string code) : IRequest<Result<ShortUrlDto>>;
}
