using Moq;
using NUnit.Framework;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Handlers;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;

using Microsoft.Extensions.Logging;
namespace JourneyMentor.Core.Application.UnitTests.Handlers;

[TestFixture]
public class PayInvoiceCommandHandlerTests
{
    private Mock<IInvoiceRepository> _invoiceRepositoryMock;
    private Mock<IApplicationDbContext> _contextMock;
    private Mock<ILogger<PayInvoiceCommandHandler>> _loggerMock;
    private PayInvoiceCommandHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _invoiceRepositoryMock = new Mock<IInvoiceRepository>();
        _contextMock = new Mock<IApplicationDbContext>();
        _loggerMock = new Mock<ILogger<PayInvoiceCommandHandler>>();
        _handler = new PayInvoiceCommandHandler(_invoiceRepositoryMock.Object, _contextMock.Object, _loggerMock.Object);
    }

    [Test]
    public async Task Handle_Should_Pay_Invoice_And_Save_Changes()
    {
        // Arrange
        var invoice = Invoice.Create(Guid.NewGuid(), 10m);
        var command = new PayInvoiceCommand(invoice.Id, Guid.NewGuid());

        _invoiceRepositoryMock.Setup(r => r.GetByIdAsync(invoice.Id, CancellationToken.None)).ReturnsAsync(invoice);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _invoiceRepositoryMock.Verify(r => r.UpdateAsync(invoice, CancellationToken.None), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(CancellationToken.None), Times.Once);
        Assert.That(invoice.Status, Is.EqualTo(InvoiceStatus.Paid));
    }
}
