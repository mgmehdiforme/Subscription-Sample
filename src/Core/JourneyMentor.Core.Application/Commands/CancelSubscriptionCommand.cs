using JourneyMentor.Core.Application.Interfaces;
using MediatR;

namespace JourneyMentor.Core.Application.Commands;

public record CancelSubscriptionCommand(Guid SubscriptionId, Guid IdempotencyKey) : IRequest, IIdempotentCommand;
