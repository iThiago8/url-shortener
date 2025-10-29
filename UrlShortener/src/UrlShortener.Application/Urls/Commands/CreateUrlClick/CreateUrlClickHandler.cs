using MediatR;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Application.Urls.Commands.CreateUrlClick
{
    public class CreateUrlClickHandler (
        IUrlRepository urlRepository
    ) : IRequestHandler<CreateUrlClickCommand>
    {
        public async Task Handle(
            CreateUrlClickCommand request,
            CancellationToken cancellationToken
        )
        {
            var urlClick = UrlClick.Create(request.ShortUrlId);

            await urlRepository.RegisterClick(urlClick);
        }
        
    }
}
