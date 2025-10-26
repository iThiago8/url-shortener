using System.Runtime.CompilerServices;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Infrastructure.Services
{
    public class Base62CodeGenerator : ICodeGenerator
    {
        private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private readonly Random _random = new();

        public string Generate()
        {
            var chars = new char[6];
            for (int i = 0; i < 6; i++)
            {
                chars[i] = Alphabet[_random.Next(Alphabet.Length)];
            }

            return new string(chars);
        }
    }
}
