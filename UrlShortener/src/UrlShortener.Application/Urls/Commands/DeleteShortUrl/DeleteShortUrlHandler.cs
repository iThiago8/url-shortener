using MediatR;
using UrlShortener.Domain.Common;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Application.Urls.Commands.DeleteShortUrl;

public class DeleteShortUrlHandler(
    IShortUrlRepository shortUrlRepository
) : IRequestHandler<DeleteShortUrlCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(
        DeleteShortUrlCommand request,
        CancellationToken cancellationToken)
    {
        var shortUrl = await shortUrlRepository.GetByIdAsync(request.Id);

        if (shortUrl == null)
            return Result<Unit>.Failure("Short URL not found");

        await shortUrlRepository.DeleteAsync(shortUrl);

        Unit unit;
        
        return Result<Unit>.Success(unit);
    }
}