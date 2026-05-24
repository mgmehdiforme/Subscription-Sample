using Moq;
using NUnit.Framework;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Handlers;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;
using Microsoft.Extensions.Logging;

namespace JourneyMentor.Core.Application.UnitTests.Handlers;

[TestFixture]
public class CreateSubscriptionCommandHandlerTests
{
    private Mock<ICustomerRepository> _customerRepositoryMock;
    private Mock<ISubscriptionRepository> _subscriptionRepositoryMock;
    private Mock<IInvoiceRepository> _invoiceRepositoryMock;
    private Mock<IApplicationDbContext> _contextMock;
    private CreateSubscriptionCommandHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _customerRepositoryMock = new Mock<ICustomerRepository>();
        _subscriptionRepositoryMock = new Mock<ISubscriptionRepository>();
        _invoiceRepositoryMock = new Mock<IInvoiceRepository>();
        _contextMock = new Mock<IApplicationDbContext>();
        _handler = new CreateSubscriptionCommandHandler(
            _customerRepositoryMock.Object,
            _subscriptionRepositoryMock.Object,
            _invoiceRepositoryMock.Object,
            _contextMock.Object);
    }

    [Test]
    public async Task Handle_Should_Create_Subscription_And_Invoice_And_Save_Changes()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new CreateSubscriptionCommand(customerId, Guid.NewGuid());
        var customer = Customer.Create("test@example.com", "Test Customer");
        
        _customerRepositoryMock.Setup(r => r.GetByIdAsync(customerId, CancellationToken.None)).ReturnsAsync(customer);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _subscriptionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Subscription>(), CancellationToken.None), Times.Once);
        _invoiceRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Invoice>(), CancellationToken.None), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(CancellationToken.None), Times.Once);
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
    }
}
