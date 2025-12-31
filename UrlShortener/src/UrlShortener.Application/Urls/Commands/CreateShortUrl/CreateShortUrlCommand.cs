using MediatR;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Common;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Application.Urls.Commands.CreateShortUrl;

public record CreateShortUrlCommand
(
    string OriginalUrl,
    string? CustomCode = null
) : IRequest<Result<ShortUrlDto>>;