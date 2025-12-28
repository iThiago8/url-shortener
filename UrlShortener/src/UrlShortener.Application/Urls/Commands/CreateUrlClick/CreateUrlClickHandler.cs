using MediatR;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Application.Urls.Commands.CreateUrlClick
{
    public class CreateUrlClickHandler (
        IUrlClickRepository urlCLickRepository
    ) : IRequestHandler<CreateUrlClickCommand>
    {
        public async Task Handle(
            CreateUrlClickCommand request,
            CancellationToken cancellationToken
        )
        {
            var urlClick = UrlClick.Create(request.ShortUrlId);

            await urlCLickRepository.RegisterClick(urlClick);
        }
        
    }
}
