using MediatR;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;
using JourneyMentor.Core.Domain.Events;

namespace JourneyMentor.Core.Application.Handlers;

public class CreateSubscriptionCommandHandler : IRequestHandler<CreateSubscriptionCommand, Guid>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IApplicationDbContext _context;

    public CreateSubscriptionCommandHandler(
        ICustomerRepository customerRepository,
        ISubscriptionRepository subscriptionRepository,
        IInvoiceRepository invoiceRepository,
        IApplicationDbContext context)
    {
        _customerRepository = customerRepository;
        _subscriptionRepository = subscriptionRepository;
        _invoiceRepository = invoiceRepository;
        _context = context;
    }

    public async Task<Guid> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer == null)
        {
            throw new Exception("Customer not found"); // In a real app, use a custom, more specific exception
        }

        var subscription = Subscription.Create(request.CustomerId);
        await _subscriptionRepository.AddAsync(subscription, cancellationToken);

        var invoice = Invoice.Create(subscription.Id, 10); // Assuming a fixed amount for simplicity
        await _invoiceRepository.AddAsync(invoice, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return subscription.Id;
    }
}
