using MediatR;

namespace JourneyMentor.Core.Application.Commands;

public record PayInvoiceCommand(Guid InvoiceId) : IRequest;
