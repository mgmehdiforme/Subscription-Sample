using MediatR;

namespace JourneyMentor.Core.Application.Commands;

public record GenerateInvoiceCommand(Guid SubscriptionId) : IRequest;
