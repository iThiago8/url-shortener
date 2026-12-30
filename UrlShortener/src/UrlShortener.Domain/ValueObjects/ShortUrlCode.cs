using UrlShortener.Domain.Common;

namespace UrlShortener.Domain.ValueObjects;

public record ShortUrlCode
{
    public const int Length = 7;
    public string Value { get; }

    private ShortUrlCode(string value)
    {
        Value = value;
    }
    
    public static ShortUrlCode LoadFromDatabase(string value) => new (value);

    public static Result<ShortUrlCode> Create(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Result<ShortUrlCode>.Failure("Code cannot be empty");

        if (code.Length > Length)
            return Result<ShortUrlCode>.Failure("Code is too long");

        if (code.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-' && c != '_'))
            return Result<ShortUrlCode>.Failure("Code must contain only ASCII letters, digits, hyphens or underscores.");

        if (ForbiddenCodes.Contains(code))
            return Result<ShortUrlCode>.Failure($"Code '{code}' is reserved.");
        
        return Result<ShortUrlCode>.Success(new ShortUrlCode(code));
    }
    
    private static readonly HashSet<string> ForbiddenCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        "api", "admin", "analytics", "swagger", "docs", "health"
    };
}
