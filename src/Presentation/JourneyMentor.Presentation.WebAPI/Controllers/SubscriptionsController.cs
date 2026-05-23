using MediatR;
using Microsoft.AspNetCore.Mvc;
using JourneyMentor.Core.Application.Commands;

namespace JourneyMentor.Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SubscriptionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubscription([FromBody] CreateSubscriptionCommand command)
    {
        var subscriptionId = await _mediator.Send(command);
        return Ok(subscriptionId);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelSubscription(Guid id, [FromBody] Guid idempotencyKey)
    {
        await _mediator.Send(new CancelSubscriptionCommand(id, idempotencyKey));
        return NoContent();
    }
}
