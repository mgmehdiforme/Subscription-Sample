using MediatR;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Domain.Models;

namespace JourneyMentor.Core.Application.Handlers;

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    // In a real application, you would inject a repository here to save the customer
    // private readonly ICustomerRepository _customerRepository;

    // public CreateCustomerCommandHandler(ICustomerRepository customerRepository)
    // {
    //     _customerRepository = customerRepository;
    // }

    public Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = Customer.Create(request.Email, request.Name);

        // In a real application, you would save the customer to the database
        // await _customerRepository.AddAsync(customer);
        // await _customerRepository.UnitOfWork.SaveChangesAsync(cancellationToken);

        return Task.FromResult(customer.Id);
    }
}
