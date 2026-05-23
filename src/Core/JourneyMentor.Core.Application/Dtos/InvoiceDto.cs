namespace JourneyMentor.Core.Application.Dtos;

public class InvoiceDto
{
    public Guid Id { get; set; }
    public Guid SubscriptionId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
}
