using MediatR;
using Microsoft.Extensions.Logging;
using JourneyMentor.Core.Domain.Events;

namespace JourneyMentor.Core.Application.DomainEventHandlers;

public class PaymentReceivedEventHandler : INotificationHandler<PaymentReceivedEvent>
{
    private readonly ILogger<PaymentReceivedEventHandler> _logger;

    public PaymentReceivedEventHandler(ILogger<PaymentReceivedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(PaymentReceivedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Domain Event: {DomainEvent}", notification.GetType().Name);

        return Task.CompletedTask;
    }
}
