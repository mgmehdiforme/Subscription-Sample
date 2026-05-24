using Moq;
using NUnit.Framework;
using JourneyMentor.Core.Application.Dtos;
using JourneyMentor.Core.Application.Handlers;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Application.Queries;
using JourneyMentor.Core.Domain.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

namespace JourneyMentor.Core.Application.UnitTests.Handlers;

[TestFixture]
public class GetCustomerByIdQueryHandlerTests
{
    private Mock<IApplicationDbContext> _contextMock;
    private Mock<ILogger<GetCustomerByIdQueryHandler>> _loggerMock;
    private GetCustomerByIdQueryHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _loggerMock = new Mock<ILogger<GetCustomerByIdQueryHandler>>();
        _handler = new GetCustomerByIdQueryHandler(_contextMock.Object, _loggerMock.Object);
    }

    [Test]
    public async Task Handle_Should_Return_CustomerDto_When_Customer_Found()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var customer = Customer.Create("test@example.com", "Test Customer");
        // Manually set ID as Create method generates it randomly
        typeof(Customer).GetProperty(nameof(Customer.Id))?.SetValue(customer, customerId);

        var customers = new List<Customer> { customer }.AsQueryable();
        var mockSet = new Mock<DbSet<Customer>>();
        mockSet.As<IQueryable<Customer>>().Setup(m => m.Provider).Returns(customers.Provider);
        mockSet.As<IQueryable<Customer>>().Setup(m => m.Expression).Returns(customers.Expression);
        mockSet.As<IQueryable<Customer>>().Setup(m => m.ElementType).Returns(customers.ElementType);
        mockSet.As<IQueryable<Customer>>().Setup(m => m.GetEnumerator()).Returns(customers.GetEnumerator());

        _contextMock.Setup(c => c.Customers).Returns(mockSet.Object);

        var query = new GetCustomerByIdQuery(customerId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(customerId));
        Assert.That(result.Email, Is.EqualTo(customer.Email));
        Assert.That(result.Name, Is.EqualTo(customer.Name));
    }

    [Test]
    public async Task Handle_Should_Return_Null_When_Customer_Not_Found()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var customers = new List<Customer>().AsQueryable();
        var mockSet = new Mock<DbSet<Customer>>();
        mockSet.As<IQueryable<Customer>>().Setup(m => m.Provider).Returns(customers.Provider);
        mockSet.As<IQueryable<Customer>>().Setup(m => m.Expression).Returns(customers.Expression);
        mockSet.As<IQueryable<Customer>>().Setup(m => m.ElementType).Returns(customers.ElementType);
        mockSet.As<IQueryable<Customer>>().Setup(m => m.GetEnumerator()).Returns(customers.GetEnumerator());

        _contextMock.Setup(c => c.Customers).Returns(mockSet.Object);

        var query = new GetCustomerByIdQuery(customerId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Null);
    }
}
