using UrlShortener.Application.Common.Models;

namespace UrlShortener.Domain.ValueObjects;

public class ShortUrlCode
{
    public string Value { get; }

    private ShortUrlCode(string value)
    {
        Value = value;
    }

    public static Result<ShortUrlCode> Create(string code)
    {
        //TODO: Validate format
        
        
        if (ForbiddenCodes.Contains(code))
            return Result<ShortUrlCode>.Failure($"Code '{code}' is reserved and cannot be used ");
        
        return Result<ShortUrlCode>.Success(new ShortUrlCode(code));
    }

    private static readonly HashSet<string> ForbiddenCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        "api", "admin", "analytics", "swagger", "docs", "health"
    };
}
