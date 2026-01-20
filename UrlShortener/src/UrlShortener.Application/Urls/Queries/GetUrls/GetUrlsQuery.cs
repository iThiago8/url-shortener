using MediatR;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Common;

namespace UrlShortener.Application.Urls.Queries.GetUrls;

public record GetUrlsQuery() : IRequest<Result<IEnumerable<ShortUrlDto>>>;