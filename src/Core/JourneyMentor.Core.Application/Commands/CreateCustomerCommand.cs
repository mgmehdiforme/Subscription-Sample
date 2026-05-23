using JourneyMentor.Core.Application.Interfaces;
using MediatR;

namespace JourneyMentor.Core.Application.Commands;

public record CreateCustomerCommand(string Email, string Name, Guid IdempotencyKey) : IRequest<Guid>, IIdempotentCommand;
