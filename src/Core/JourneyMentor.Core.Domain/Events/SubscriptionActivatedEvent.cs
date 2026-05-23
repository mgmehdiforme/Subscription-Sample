namespace JourneyMentor.Core.Domain.Events;

public class SubscriptionActivatedEvent : DomainEvent
{
    public Guid SubscriptionId { get; }

    public SubscriptionActivatedEvent(Guid subscriptionId)
    {
        SubscriptionId = subscriptionId;
    }
}
