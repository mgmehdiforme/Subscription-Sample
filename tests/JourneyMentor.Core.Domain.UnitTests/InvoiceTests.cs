using JourneyMentor.Core.Domain.Models;
using NUnit.Framework;

namespace JourneyMentor.Core.Domain.UnitTests;

[TestFixture]
public class InvoiceTests
{
    [Test]
    public void Create_Should_Return_New_Invoice()
    {
        // Arrange
        var subscriptionId = Guid.NewGuid();
        var amount = 100.0m;

        // Act
        var invoice = Invoice.Create(subscriptionId, amount);

        // Assert
        Assert.That(invoice, Is.Not.Null);
        Assert.That(invoice.SubscriptionId, Is.EqualTo(subscriptionId));
        Assert.That(invoice.Amount, Is.EqualTo(amount));
        Assert.That(invoice.Status, Is.EqualTo(InvoiceStatus.Unpaid));
        Assert.That(invoice.Id, Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public void MarkAsPaid_Should_Set_Status_To_Paid()
    {
        // Arrange
        var invoice = Invoice.Create(Guid.NewGuid(), 100.0m);

        // Act
        invoice.MarkAsPaid();

        // Assert
        Assert.That(invoice.Status, Is.EqualTo(InvoiceStatus.Paid));
    }

    [Test]
    public void MarkAsPaid_When_Already_Paid_Should_Throw_InvalidOperationException()
    {
        // Arrange
        var invoice = Invoice.Create(Guid.NewGuid(), 100.0m);
        invoice.MarkAsPaid();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => invoice.MarkAsPaid());
    }
}
