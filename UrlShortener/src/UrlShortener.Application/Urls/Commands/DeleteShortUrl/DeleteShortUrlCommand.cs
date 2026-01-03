using MediatR;
using UrlShortener.Domain.Common;

namespace UrlShortener.Application.Urls.Commands.DeleteShortUrl;

public record DeleteShortUrlCommand(
    Guid Id
) : IRequest<Result<Unit>>;
