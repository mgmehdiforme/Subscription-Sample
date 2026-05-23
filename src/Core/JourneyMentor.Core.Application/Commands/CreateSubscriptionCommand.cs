using MediatR;

namespace JourneyMentor.Core.Application.Commands;

public record CreateSubscriptionCommand(Guid CustomerId, Guid IdempotencyKey) : IRequest<Guid>, IIdempotentCommand;
