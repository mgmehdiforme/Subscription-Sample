using JourneyMentor.Core.Domain.Events;

namespace JourneyMentor.Core.Domain.Models;

public enum SubscriptionStatus
{
    Active,
    Canceled
}

public class Subscription : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public SubscriptionStatus Status { get; private set; }

    private Subscription(Guid id, Guid customerId)
    {
        Id = id;
        CustomerId = customerId;
        Status = SubscriptionStatus.Active;

        AddDomainEvent(new SubscriptionActivatedEvent(Id));
    }

    public static Subscription Create(Guid customerId)
    {
        // Add validation and domain logic here
        return new Subscription(Guid.NewGuid(), customerId);
    }

    public void Cancel()
    {
        // Add domain logic here, e.g., check if already canceled
        Status = SubscriptionStatus.Canceled;
    }
}
