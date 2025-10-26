using MediatR;
using UrlShortener.Application.Common.Models;
using UrlShortener.Application.Urls.DTOs;

namespace UrlShortener.Application.Urls.Commands.CreateShortUrl
{
    public record CreateShortUrlCommand
    (
        string OriginalUrl,
        string? CustomeCode = null
    ) : IRequest<Result<ShortUrlDto>>;
}
