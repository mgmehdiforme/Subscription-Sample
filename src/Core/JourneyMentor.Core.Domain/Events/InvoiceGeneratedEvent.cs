namespace JourneyMentor.Core.Domain.Events;

public class InvoiceGeneratedEvent : DomainEvent
{
    public Guid InvoiceId { get; }

    public InvoiceGeneratedEvent(Guid invoiceId)
    {
        InvoiceId = invoiceId;
    }
}
