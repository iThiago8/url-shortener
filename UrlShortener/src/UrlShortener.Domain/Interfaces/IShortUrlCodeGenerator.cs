using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Domain.Interfaces;

public interface IShortUrlCodeGenerator
{
    ShortUrlCode Generate();
}