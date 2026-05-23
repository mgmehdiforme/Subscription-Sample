using MediatR;

namespace JourneyMentor.Core.Application.Commands;

public record CancelSubscriptionCommand(Guid SubscriptionId) : IRequest;
