using MediatR;
using Microsoft.AspNetCore.Mvc;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Queries;

namespace JourneyMentor.Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerCommand command)
    {
        var customerId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetCustomerById), new { id = customerId }, null);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(Guid id)
    {
        var customer = await _mediator.Send(new GetCustomerByIdQuery(id));
        return customer != null ? Ok(customer) : NotFound();
    }
}
