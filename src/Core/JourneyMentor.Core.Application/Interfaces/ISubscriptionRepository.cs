using JourneyMentor.Core.Domain.Models;

namespace JourneyMentor.Core.Application.Interfaces;

public interface ISubscriptionRepository
{
    Task AddAsync(Subscription subscription, CancellationToken cancellationToken = default);
}
