using Microsoft.AspNetCore.Http;
using UrlShortener.Application.Interfaces;

namespace UrlShortener.Infrastructure.Services;

public class UrlService(IHttpContextAccessor httpContextAccessor) : IUrlService
{
    public string GetBaseUrl()
    {
        var request = httpContextAccessor.HttpContext?.Request;

        return request == null ? "https://localhost:5001" : $"{request.Scheme}://{request.Host}";
    }
}