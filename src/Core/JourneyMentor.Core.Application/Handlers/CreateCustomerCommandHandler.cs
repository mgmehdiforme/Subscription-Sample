using Microsoft.Extensions.Logging;
using MediatR;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;

namespace JourneyMentor.Core.Application.Handlers;

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CreateCustomerCommandHandler> _logger;

    public CreateCustomerCommandHandler(ICustomerRepository customerRepository, IApplicationDbContext context, ILogger<CreateCustomerCommandHandler> logger)
    {
        _customerRepository = customerRepository;
        _context = context;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating customer with email {Email}", request.Email);
        var customer = Customer.Create(request.Email, request.Name);

        await _customerRepository.AddAsync(customer, cancellationToken);
        var result = await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("{Result} records saved to the database.", result);

        return customer.Id;
    }
}
