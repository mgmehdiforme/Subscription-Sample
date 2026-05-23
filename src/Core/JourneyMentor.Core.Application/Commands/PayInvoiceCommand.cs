using MediatR;

namespace JourneyMentor.Core.Application.Commands;

public record PayInvoiceCommand(Guid InvoiceId, Guid IdempotencyKey) : IRequest, IIdempotentCommand;
