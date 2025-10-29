using MediatR;

namespace UrlShortener.Application.Urls.Commands.CreateUrlClick
{
    public record CreateUrlClickCommand : IRequest
    {
        public required Guid ShortUrlId { get; init; }
        public DateTime ClickedAt { get; init; } = DateTime.UtcNow;
        public string? Country { get; init; }
        public string? Device { get; init; }
    }
}
