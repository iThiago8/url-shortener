using MediatR;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Application.Urls.Enums;
using UrlShortener.Application.Urls.Queries.GetUrlAnalytics;

namespace UrlShortener.API.Controllers;

[ApiController]
public class UrlClickController(
    IMediator mediator
) : ControllerBase
{
    [HttpGet("api/analytics/{shortCode}")]
    public async Task<IActionResult> GetTotalClicks([FromRoute] string shortCode ,[FromQuery] AnalyticsPeriod period)
    {
        var query = new GetUrlAnalyticsQuery(shortCode, period);
        
        var result = await mediator.Send(query);

        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Value);
    }
}