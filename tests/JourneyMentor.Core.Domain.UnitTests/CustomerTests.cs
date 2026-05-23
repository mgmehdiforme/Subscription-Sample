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
        Assert.IsNotNull(customer);
        Assert.AreEqual(email, customer.Email);
        Assert.AreEqual(name, customer.Name);
        Assert.AreNotEqual(Guid.Empty, customer.Id);
    }
}
