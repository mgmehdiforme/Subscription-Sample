using MediatR;
using Microsoft.AspNetCore.Mvc;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Queries;

namespace JourneyMentor.Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IMediator _mediator;

    public InvoicesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{id}/pay")]
    public async Task<IActionResult> PayInvoice(Guid id, [FromBody] Guid idempotencyKey)
    {
        await _mediator.Send(new PayInvoiceCommand(id, idempotencyKey));
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetInvoices([FromQuery] Guid customerId)
    {
        var invoices = await _mediator.Send(new GetInvoicesQuery(customerId));
        return Ok(invoices);
    }
}
