using Moq;
using NUnit.Framework;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Handlers;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;
using Microsoft.Extensions.Logging;

namespace JourneyMentor.Core.Application.UnitTests.Handlers;

[TestFixture]
public class CreateCustomerCommandHandlerTests
{
    private Mock<ICustomerRepository> _customerRepositoryMock;
    private Mock<IApplicationDbContext> _contextMock;
    private Mock<ILogger<CreateCustomerCommandHandler>> _loggerMock;
    private CreateCustomerCommandHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _customerRepositoryMock = new Mock<ICustomerRepository>();
        _contextMock = new Mock<IApplicationDbContext>();
        _loggerMock = new Mock<ILogger<CreateCustomerCommandHandler>>();
        _handler = new CreateCustomerCommandHandler(_customerRepositoryMock.Object, _contextMock.Object, _loggerMock.Object);
    }

    [Test]
    public async Task Handle_Should_Create_Customer_And_Save_Changes()
    {
        // Arrange
        var command = new CreateCustomerCommand("test@example.com", "Test Customer", Guid.NewGuid());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _customerRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Customer>(), CancellationToken.None), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(CancellationToken.None), Times.Once);
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
    }
}
