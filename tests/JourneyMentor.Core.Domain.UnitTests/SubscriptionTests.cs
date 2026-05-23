using JourneyMentor.Core.Domain.Models;
using NUnit.Framework;

namespace JourneyMentor.Core.Domain.UnitTests;

[TestFixture]
public class SubscriptionTests
{
    [Test]
    public void Create_Should_Return_New_Subscription()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        // Act
        var subscription = Subscription.Create(customerId);

        // Assert
        Assert.That(subscription, Is.Not.Null);
        Assert.That(subscription.CustomerId, Is.EqualTo(customerId));
        Assert.That(subscription.Status, Is.EqualTo(SubscriptionStatus.Active));
        Assert.That(subscription.Id, Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public void Cancel_Should_Set_Status_To_Canceled()
    {
        // Arrange
        var subscription = Subscription.Create(Guid.NewGuid());

        // Act
        subscription.Cancel();

        // Assert
        Assert.That(subscription.Status, Is.EqualTo(SubscriptionStatus.Canceled));
    }
}
