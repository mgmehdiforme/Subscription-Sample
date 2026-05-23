using MediatR;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;

namespace JourneyMentor.Core.Application.Handlers;

public class GenerateInvoiceCommandHandler : IRequestHandler<GenerateInvoiceCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public GenerateInvoiceCommandHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task Handle(GenerateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = Invoice.Create(request.SubscriptionId, 10); // Assuming a fixed amount
        await _invoiceRepository.AddAsync(invoice, cancellationToken);
    }
}
