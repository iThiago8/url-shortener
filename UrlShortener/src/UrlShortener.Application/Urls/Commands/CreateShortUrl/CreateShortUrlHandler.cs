using MediatR;
using Microsoft.AspNetCore.Http;
using UrlShortener.Application.Common.Models;
using UrlShortener.Application.Urls.DTOs;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Domain.ValueObjects;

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
            string code;

            if (!string.IsNullOrEmpty(request.CustomeCode))
            {
                
            }
                
            
            try
            {
                code = request.CustomeCode ?? await GenerateUniqueCodeAsync();
            }
            catch (InvalidOperationException ex)
            {
                return Result<ShortUrlDto>.Failure(ex.Message);
            }


            var codeResult = ShortUrlCode.Create(code);

            if (!codeResult.IsSuccess)
                return Result<ShortUrlDto>.Failure(codeResult.Error);
            
            var shortUrl = ShortUrl.Create(request.OriginalUrl, codeResult.Value);

            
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

        private string GetBaseUrl()
        {
            var request = httpContextAccessor.HttpContext?.Request;

            return request == null ? "https://localhost:5001" : $"{request.Scheme}://{request.Host}";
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
                    throw new InvalidOperationException("Unable to generate unique code. Please try again");
            } while (await shortUrlRepository.CodeExistsAsync(code));

            return code;
        }
    }
}
