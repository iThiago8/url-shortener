using MediatR;
using Microsoft.AspNetCore.Http;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Common;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Application.Urls.Commands.CreateShortUrl;

public class CreateShortUrlHandler(
    IShortUrlRepository shortUrlRepository,
    IShortUrlCodeGenerator shortUrlCodeGenerator,
    IHttpContextAccessor httpContextAccessor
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

        var baseUrl = GetBaseUrl();

        var dto = new ShortUrlDto
        {
            Id = shortUrl.Id,
            Code = shortUrl.Code.Value,
            OriginalUrl = shortUrl.OriginalUrl.Value,
            ShortUrl = $"{baseUrl}/{shortUrl.Code.Value}",
            CreatedAt = shortUrl.CreatedAt
        };

        return Result<ShortUrlDto>.Success(dto);
    }

    private string GetBaseUrl()
    {
        var request = httpContextAccessor.HttpContext?.Request;

        return request == null ? "https://localhost:5001" : $"{request.Scheme}://{request.Host}";
    }

    private async Task<Result<ShortUrlCode>> GenerateUniqueCodeAsync()
    {
        ShortUrlCode code;
        var attempts = 0;
        const int maxAttempts = 10;

        do
        {
            code = shortUrlCodeGenerator.Generate();
            attempts++;

            if (attempts >= maxAttempts)
                return Result<ShortUrlCode>.Failure("System is busy generating codes. Please try again.");
        } while (await shortUrlRepository.CodeExistsAsync(code));

        return Result<ShortUrlCode>.Success(code);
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