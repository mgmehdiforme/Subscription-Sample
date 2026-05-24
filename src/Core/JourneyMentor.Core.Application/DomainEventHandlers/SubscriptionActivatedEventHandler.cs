using MediatR;
using Microsoft.Extensions.Logging;
using JourneyMentor.Core.Domain.Events;

namespace JourneyMentor.Core.Application.DomainEventHandlers;

public class SubscriptionActivatedEventHandler : INotificationHandler<SubscriptionActivatedEvent>
{
    private readonly ILogger<SubscriptionActivatedEventHandler> _logger;

    public SubscriptionActivatedEventHandler(ILogger<SubscriptionActivatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(SubscriptionActivatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Domain Event: {DomainEvent}", notification.GetType().Name);

        // Here you would implement the logic to send a notification, for example.

        return Task.CompletedTask;
    }
}
