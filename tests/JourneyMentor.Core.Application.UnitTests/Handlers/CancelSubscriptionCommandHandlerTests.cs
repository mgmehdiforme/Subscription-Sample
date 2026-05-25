using Moq;
using NUnit.Framework;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Handlers;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;

using Microsoft.Extensions.Logging;
namespace JourneyMentor.Core.Application.UnitTests.Handlers;

[TestFixture]
public class CancelSubscriptionCommandHandlerTests
{
    private Mock<ISubscriptionRepository> _subscriptionRepositoryMock;
    private Mock<IApplicationDbContext> _contextMock;
    private Mock<ILogger<CancelSubscriptionCommandHandler>> _loggerMock;
    private CancelSubscriptionCommandHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _subscriptionRepositoryMock = new Mock<ISubscriptionRepository>();
        _contextMock = new Mock<IApplicationDbContext>();
        _loggerMock = new Mock<ILogger<CancelSubscriptionCommandHandler>>();
        _handler = new CancelSubscriptionCommandHandler(_subscriptionRepositoryMock.Object, _contextMock.Object, _loggerMock.Object);
    }

    [Test]
    public async Task Handle_Should_Cancel_Subscription_And_Save_Changes()
    {
        // Arrange
        var subscription = Subscription.Create(Guid.NewGuid());
        var command = new CancelSubscriptionCommand(subscription.Id, Guid.NewGuid());

        _subscriptionRepositoryMock.Setup(r => r.GetByIdAsync(subscription.Id, CancellationToken.None)).ReturnsAsync(subscription);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _subscriptionRepositoryMock.Verify(r => r.UpdateAsync(subscription, CancellationToken.None), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(CancellationToken.None), Times.Once);
        Assert.That(subscription.Status, Is.EqualTo(SubscriptionStatus.Canceled));
    }
}
