using MediatR;

namespace JourneyMentor.Core.Application.Commands;

public record CreateCustomerCommand(string Email, string Name, Guid IdempotencyKey) : IRequest<Guid>, IIdempotentCommand;
