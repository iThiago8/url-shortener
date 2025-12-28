using MediatR;
using Microsoft.AspNetCore.Http;
using UrlShortener.Application.Common.Models;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Application.Urls.Commands.CreateShortUrl
{
    public class CreateShortUrlHandler(
        IShortUrlRepository shortUrlRepository,
        ICodeGenerator codeGenerator,
        IHttpContextAccessor httpContextAccessor
    ) : IRequestHandler<CreateShortUrlCommand, Result<ShortUrlDto>>
    {
        public async Task<Result<ShortUrlDto>> Handle(
            CreateShortUrlCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var code = request.CustomeCode ?? await GenerateUniqueCodeAsync();

                if (await shortUrlRepository.CodeExistsAsync(code))
                    return Result<ShortUrlDto>.Failure("Code already exists");

                var shortUrl = ShortUrl.Create(request.OriginalUrl, code);

                await shortUrlRepository.CreateAsync(shortUrl);

                var baseUrl = GetBaseUrl();

                var dto = new ShortUrlDto
                {
                    Id = shortUrl.Id,
                    Code = shortUrl.Code,
                    OriginalUrl = shortUrl.OriginalUrl,
                    ShortUrl = $"{baseUrl}/{shortUrl.Code}",
                    CreatedAt = shortUrl.CreatedAt
                };

                return Result<ShortUrlDto>.Success(dto);
            }
            catch (ArgumentException ex)
            {
                return Result<ShortUrlDto>.Failure(ex.Message);
            }
        }

        private string GetBaseUrl()
        {
            var request = httpContextAccessor.HttpContext?.Request;

            if (request == null)
                return "https://localhost:5001";

            return $"{request.Scheme}://{request.Host}";
        }

        private async Task<string> GenerateUniqueCodeAsync()
        {
            string code;
            int attempts = 0;
            const int maxAttempts = 10;

            do
            {
                code = codeGenerator.Generate();
                attempts++;

                if (attempts >= maxAttempts)
                    throw new InvalidOperationException("Failed to generate unique code");
            } while (await shortUrlRepository.CodeExistsAsync(code));

            return code;
        }
    }
}
