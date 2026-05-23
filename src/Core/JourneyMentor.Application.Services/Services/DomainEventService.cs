using MediatR;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Events;

namespace JourneyMentor.Infrastructure.Persistence.Services;

public class DomainEventService : IDomainEventService
{
    private readonly IPublisher _mediator;

    public DomainEventService(IPublisher mediator)
    {
        _mediator = mediator;
    }

    public async Task Publish(DomainEvent domainEvent)
    {
        await _mediator.Publish(domainEvent);
    }
}
