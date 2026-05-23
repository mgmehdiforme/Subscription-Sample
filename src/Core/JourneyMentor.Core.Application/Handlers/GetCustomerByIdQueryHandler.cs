using MediatR;
using JourneyMentor.Core.Application.Queries;
using JourneyMentor.Core.Application.Dtos;
using JourneyMentor.Core.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JourneyMentor.Core.Application.Handlers;

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly IApplicationDbContext _context;

    public GetCustomerByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (customer == null)
        {
            return null;
        }

        return new CustomerDto
        {
            Id = customer.Id,
            Email = customer.Email,
            Name = customer.Name
        };
    }
}
