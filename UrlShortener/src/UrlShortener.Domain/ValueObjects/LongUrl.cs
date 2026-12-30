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
        if (string.IsNullOrWhiteSpace(url) || url.Length > 2048 ||
            !Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
            string.IsNullOrEmpty(uri.Host))
            return Result<LongUrl>.Failure("Not a valid URL");
            
        return Result<LongUrl>.Success(new LongUrl(url));
    }
}
