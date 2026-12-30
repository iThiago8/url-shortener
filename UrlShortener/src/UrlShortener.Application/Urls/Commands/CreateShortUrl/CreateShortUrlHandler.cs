using MediatR;
using Microsoft.AspNetCore.Http;
using UrlShortener.Application.Interfaces;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Common;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Application.Urls.Commands.CreateShortUrl;

public class CreateShortUrlHandler(
    IShortUrlRepository shortUrlRepository,
    IShortUrlCodeGenerator shortUrlCodeGenerator,
    IUrlService urlService
) : IRequestHandler<CreateShortUrlCommand, Result<ShortUrlDto>>
{
    public async Task<Result<ShortUrlDto>> Handle(
        CreateShortUrlCommand request,
        CancellationToken cancellationToken)
    {
        var codeResult = await GetCodeAsync(request.CustomCode);

        if (!codeResult.IsSuccess)
            return Result<ShortUrlDto>.Failure(codeResult.Error);

        var code = codeResult.Value;
        
        var longUrlResult = LongUrl.Create(request.OriginalUrl);

        if (!longUrlResult.IsSuccess)
            return Result<ShortUrlDto>.Failure(longUrlResult.Error);

        var shortUrlResult = ShortUrl.Create(longUrlResult.Value, code);

        if (!shortUrlResult.IsSuccess)
            return Result<ShortUrlDto>.Failure(shortUrlResult.Error);

        var shortUrl = shortUrlResult.Value; 
            
        await shortUrlRepository.CreateAsync(shortUrl);

        var baseUrl = urlService.GetBaseUrl();

        var dto = new ShortUrlDto
        {
            Id = shortUrl.Id,
            Code = shortUrl.Code.Value,
            OriginalUrl = shortUrl.OriginalUrl.Value,
            ShortUrl = $"{baseUrl}/{shortUrl.Code.Value}",
            CreatedAt = shortUrl.CreatedAt,
            ExpiresAt = shortUrl.ExpiresAt,
            IsActive = shortUrl.IsActive
        };

        return Result<ShortUrlDto>.Success(dto);
    }

    private async Task<Result<ShortUrlCode>> GenerateUniqueCodeAsync()
    {
        const int maxAttempts = 10;

        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var code = shortUrlCodeGenerator.Generate();
            if (!await shortUrlRepository.CodeExistsAsync(code))
                return Result<ShortUrlCode>.Success(code);
        }

        return Result<ShortUrlCode>.Failure("System is busy generating codes. Please try again.");
    }

    private async Task<Result<ShortUrlCode>> GetCodeAsync(string? customCode)
    {
        if (string.IsNullOrEmpty(customCode)) 
            return await GenerateUniqueCodeAsync();
        
        var creationResult = ShortUrlCode.Create(customCode);

        if (!creationResult.IsSuccess)
            return Result<ShortUrlCode>.Failure(creationResult.Error);

        if (await shortUrlRepository.CodeExistsAsync(creationResult.Value))
            return Result<ShortUrlCode>.Failure("Code already in use.");

        return Result<ShortUrlCode>.Success(creationResult.Value);
    }
}
