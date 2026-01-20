using MediatR;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Application.Urls.Commands.CreateShortUrl;
using UrlShortener.Application.Urls.Commands.CreateUrlClick;
using UrlShortener.Application.Urls.Commands.DeleteShortUrl;
using UrlShortener.Application.Urls.Queries.GetUrlByCode;
using UrlShortener.Application.Urls.Queries.GetUrls;

namespace UrlShortener.API.Controllers;

[ApiController]
public class ShortUrlController(
    IMediator mediator,
    IServiceProvider serviceProvider,
    ILogger<ShortUrlController> logger
) : ControllerBase
{
    [HttpPost("api/urls")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateShortUrl([FromBody] CreateShortUrlCommand command)
    {
        var result = await mediator.Send(command);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpGet("api/urls/")]
    public async Task<IActionResult> GetShortUrls()
    {
        // Im
        
        var result = await mediator.Send(new GetUrlsQuery());

        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Value);
    }


    [HttpGet("api/urls/{code}")]
    public async Task<IActionResult> GetShortUrlByCode([FromRoute] string code)
    {
        var result = await mediator.Send(new GetUrlByCodeQuery(code));

        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Value);
    }
    
    [HttpGet("{code}")]
    public async Task<IActionResult> RedirectToOriginalUrl([FromRoute] string code)
    {
        var result = await mediator.Send(new GetUrlByCodeQuery(code));

        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        var shortUrlId = result.Value.Id;

        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var mediatorService = scope.ServiceProvider.GetRequiredService<IMediator>();

                var command = new CreateUrlClickCommand
                {
                    ShortUrlId = shortUrlId,
                    ClickedAt = DateTime.UtcNow,
                    Device = null,
                    Country = null
                };

                await mediatorService.Send(command);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error recording click for {Code}", code);
            }
        });

        return Redirect(result.Value!.OriginalUrl);
    }

    [HttpDelete("api/urls/{id}")]
    public async Task<IActionResult> DeleteShortUrl([FromRoute] Guid id)
    {
        var result = await mediator.Send(new DeleteShortUrlCommand(id));

        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
    
}