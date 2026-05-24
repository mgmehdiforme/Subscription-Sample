using MediatR;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;

using Microsoft.Extensions.Logging;

namespace JourneyMentor.Core.Application.Handlers;

public class GenerateInvoiceCommandHandler : IRequestHandler<GenerateInvoiceCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly ILogger<GenerateInvoiceCommandHandler> _logger;

    public GenerateInvoiceCommandHandler(IInvoiceRepository invoiceRepository, ISubscriptionRepository subscriptionRepository, ILogger<GenerateInvoiceCommandHandler> logger)
    {
        _invoiceRepository = invoiceRepository;
        _subscriptionRepository = subscriptionRepository;
        _logger = logger;
    }

    public async Task Handle(GenerateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(request.SubscriptionId, cancellationToken);

        if (subscription == null || subscription.Status != JourneyMentor.Core.Domain.Models.SubscriptionStatus.Active)
        {
            _logger.LogWarning("Cannot generate invoice for subscription {SubscriptionId}: Subscription not found or not active.", request.SubscriptionId);
            return;
        }

        var invoice = Invoice.Create(request.SubscriptionId, 10); // Assuming a fixed amount
        await _invoiceRepository.AddAsync(invoice, cancellationToken);
    }
}
