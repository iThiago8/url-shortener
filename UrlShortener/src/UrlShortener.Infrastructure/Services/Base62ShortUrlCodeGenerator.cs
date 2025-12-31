using UrlShortener.Domain.Interfaces;
using UrlShortener.Domain.ValueObjects;

namespace UrlShortener.Infrastructure.Services;

public class Base62ShortUrlCodeGenerator : IShortUrlCodeGenerator
{
    private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private readonly Random _random = new();

    public ShortUrlCode Generate()
    {
        while (true)
        {
            var chars = new char[ShortUrlCode.Length];
            
            for (var i = 0; i < ShortUrlCode.Length; i++)
            {
                chars[i] = Alphabet[_random.Next(Alphabet.Length)];
            }

            var shortUrlCodeResult = ShortUrlCode.Create(new string(chars));

            if (shortUrlCodeResult.IsSuccess)
                return shortUrlCodeResult.Value;
        }
    }
}