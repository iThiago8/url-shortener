using MediatR;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Application.Urls.Commands.CreateShortUrl;
using UrlShortener.Application.Urls.Queries.GetUrlByCode;

namespace UrlShortener.API.Controllers
{
    [ApiController]
    public class UrlsController(IMediator mediator) : ControllerBase
    {
        [HttpPost("api/urls")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateShortUrl([FromBody] CreateShortUrlCommand command)
        {
            var result = await mediator.Send(command);

            if (result.IsSuccess)
                return Ok(result.Value);
            else
                return BadRequest(new { error = result.Error });
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> RedirectToOriginalUrl([FromRoute] string code)
        {
            var query = new GetUrlByCodeQuery(code);
            var result = await mediator.Send(query);

            if (!result.IsSuccess)
                return NotFound(new { error = result.Error });

            return Redirect(result.Value!.OriginalUrl);
        }
    }
}
