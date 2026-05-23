using JourneyMentor.Core.Domain.Events;

namespace JourneyMentor.Core.Domain.Models;

public enum InvoiceStatus
{
    Unpaid,
    Paid
}

public class Invoice : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid SubscriptionId { get; private set; }
    public decimal Amount { get; private set; }
    public InvoiceStatus Status { get; private set; }

    private Invoice(Guid id, Guid subscriptionId, decimal amount)
    {
        Id = id;
        SubscriptionId = subscriptionId;
        Amount = amount;
        Status = InvoiceStatus.Unpaid;

        AddDomainEvent(new InvoiceGeneratedEvent(Id));
    }

    public static Invoice Create(Guid subscriptionId, decimal amount)
    {
        // Add validation and domain logic here
        return new Invoice(Guid.NewGuid(), subscriptionId, amount);
    }

    public void MarkAsPaid()
    {
        // Add domain logic here, e.g., check if already paid
        if (Status == InvoiceStatus.Paid)
        {
            throw new InvalidOperationException("Invoice is already paid.");
        }
        Status = InvoiceStatus.Paid;

        AddDomainEvent(new PaymentReceivedEvent(Id, Amount));
    }
}
