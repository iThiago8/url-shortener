using MediatR;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Common;

namespace UrlShortener.Application.Urls.Queries.GetUrlByCode
{
    public record GetUrlByCodeQuery(string Code) : IRequest<Result<ShortUrlDto>>;
}
