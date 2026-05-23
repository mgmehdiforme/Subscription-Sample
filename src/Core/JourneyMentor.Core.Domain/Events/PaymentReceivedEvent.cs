namespace JourneyMentor.Core.Domain.Events;

public class PaymentReceivedEvent : DomainEvent
{
    public Guid InvoiceId { get; }
    public decimal Amount { get; }

    public PaymentReceivedEvent(Guid invoiceId, decimal amount)
    {
        InvoiceId = invoiceId;
        Amount = amount;
    }
}
