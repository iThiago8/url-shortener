using UrlShortener.Domain.Common;

namespace UrlShortener.Domain.ValueObjects;

public record LongUrl
{
    public string Value { get; }

    private LongUrl(string value)
    {
        Value = value;
    }

    public static LongUrl LoadFromDatabase(string value) => new (value);
    
    public static Result<LongUrl> Create(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out _))
            return Result<LongUrl>.Failure("Not a valid URL");
            
        return Result<LongUrl>.Success(new LongUrl(url));
    }
}