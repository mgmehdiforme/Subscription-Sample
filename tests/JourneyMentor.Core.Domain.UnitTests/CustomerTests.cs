using JourneyMentor.Core.Domain.Models;
using NUnit.Framework;

namespace JourneyMentor.Core.Domain.UnitTests;

[TestFixture]
public class CustomerTests
{
    [Test]
    public void Create_Should_Return_New_Customer()
    {
        // Arrange
        var email = "test@example.com";
        var name = "Test Customer";

        // Act
        var customer = Customer.Create(email, name);

        // Assert
        Assert.That(customer, Is.Not.Null);
        Assert.That(customer.Email, Is.EqualTo(email));
        Assert.That(customer.Name, Is.EqualTo(name));
        Assert.That(customer.Id, Is.Not.EqualTo(Guid.Empty));
    }
}
