using MediatR;
using Microsoft.Extensions.Logging;
using JourneyMentor.Core.Domain.Events;

namespace JourneyMentor.Core.Application.DomainEventHandlers;

public class InvoiceGeneratedEventHandler : INotificationHandler<InvoiceGeneratedEvent>
{
    private readonly ILogger<InvoiceGeneratedEventHandler> _logger;

    public InvoiceGeneratedEventHandler(ILogger<InvoiceGeneratedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(InvoiceGeneratedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Domain Event: {DomainEvent}", notification.GetType().Name);

        return Task.CompletedTask;
    }
}
