using FluentValidation;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Application.Urls.Commands.CreateShortUrl;

public class CreateShortUrlCommandValidator : AbstractValidator<CreateShortUrlCommand>
{
    public CreateShortUrlCommandValidator()
    {
        RuleFor(c => c.OriginalUrl).NotEmpty();
        RuleFor(c => c.CustomCode).MaximumLength(ShortUrlCode.Length).When(c => !string.IsNullOrEmpty(c.CustomCode));
    }
}
