using MediatR;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Events;
using JourneyMentor.Core.Domain.Models;

namespace JourneyMentor.Core.Application.Handlers;

using Microsoft.Extensions.Logging;

public class PayInvoiceCommandHandler : IRequestHandler<PayInvoiceCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<PayInvoiceCommandHandler> _logger;

    public PayInvoiceCommandHandler(IInvoiceRepository invoiceRepository, IApplicationDbContext context, ILogger<PayInvoiceCommandHandler> logger)
    {
        _invoiceRepository = invoiceRepository;
        _context = context;
        _logger = logger;
    }

    public async Task Handle(PayInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(request.InvoiceId, cancellationToken);
        if (invoice == null)
        {
            throw new Exception("Invoice not found");
        }

        invoice.MarkAsPaid();

        await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
