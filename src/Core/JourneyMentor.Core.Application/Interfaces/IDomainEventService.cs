using JourneyMentor.Core.Domain.Events;

namespace JourneyMentor.Core.Application.Interfaces;

public interface IDomainEventService
{
    Task Publish(DomainEvent domainEvent);
}
