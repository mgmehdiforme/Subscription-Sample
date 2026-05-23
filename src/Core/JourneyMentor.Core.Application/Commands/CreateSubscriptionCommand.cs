using MediatR;

namespace JourneyMentor.Core.Application.Commands;

public record CreateSubscriptionCommand(Guid CustomerId) : IRequest<Guid>;
