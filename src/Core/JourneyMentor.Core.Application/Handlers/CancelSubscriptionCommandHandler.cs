using MediatR;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Interfaces;

namespace JourneyMentor.Core.Application.Handlers;

public class CancelSubscriptionCommandHandler : IRequestHandler<CancelSubscriptionCommand>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IApplicationDbContext _context;

    public CancelSubscriptionCommandHandler(ISubscriptionRepository subscriptionRepository, IApplicationDbContext context)
    {
        _subscriptionRepository = subscriptionRepository;
        _context = context;
    }

    public async Task Handle(CancelSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(request.SubscriptionId, cancellationToken);
        if (subscription == null)
        {
            throw new Exception("Subscription not found");
        }

        subscription.Cancel();

        await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
