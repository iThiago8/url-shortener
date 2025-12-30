using UrlShortener.Domain.Common;

namespace UrlShortener.Domain.ValueObjects;

public record ShortUrlCode
{
    public string Value { get; }

    private ShortUrlCode(string value)
    {
        Value = value;
    }

    public static Result<ShortUrlCode> Create(string code)
    {
        if (string.IsNullOrEmpty(code))
            return Result<ShortUrlCode>.Failure("Code cannot be empty");

        if (code.Length > 10)
            return Result<ShortUrlCode>.Failure("Code is too long");

        if (ForbiddenCodes.Contains(code))
            return Result<ShortUrlCode>.Failure($"Code '{code}' is reserved.");
        
        return Result<ShortUrlCode>.Success(new ShortUrlCode(code));
    }
    
    private static readonly HashSet<string> ForbiddenCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        "api", "admin", "analytics", "swagger", "docs", "health"
    };
}
