using MediatR;
using Microsoft.AspNetCore.Mvc;
using JourneyMentor.Core.Application.Commands;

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
    public IActionResult GetCustomerById(Guid id)
    {
        // In a real app, you would have a query to get the customer by id
        return Ok();
    }
}
