using MediatR;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;

namespace JourneyMentor.Core.Application.Handlers;

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IApplicationDbContext _context;

    public CreateCustomerCommandHandler(ICustomerRepository customerRepository, IApplicationDbContext context)
    {
        _customerRepository = customerRepository;
        _context = context;
    }

    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = Customer.Create(request.Email, request.Name);

        await _customerRepository.AddAsync(customer, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }
}
