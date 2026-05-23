using JourneyMentor.Core.Domain.Events;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace JourneyMentor.Core.Domain.Models;

public abstract class AggregateRoot
{
    private readonly List<DomainEvent> _domainEvents = new();

    [NotMapped]
    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public void AddDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
