using MediatR;
using JourneyMentor.Core.Application.Queries;
using JourneyMentor.Core.Application.Dtos;
using JourneyMentor.Core.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JourneyMentor.Core.Application.Handlers;

using Microsoft.Extensions.Logging;

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GetCustomerByIdQueryHandler> _logger;

    public GetCustomerByIdQueryHandler(IApplicationDbContext context, ILogger<GetCustomerByIdQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Querying for customer with ID {Id}", request.Id);
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (customer == null)
        {
            _logger.LogWarning("Customer with ID {Id} not found.", request.Id);
            return null;
        }

        _logger.LogInformation("Customer with ID {Id} found.", request.Id);
        return new CustomerDto
        {
            Id = customer.Id,
            Email = customer.Email,
            Name = customer.Name
        };
    }
}
