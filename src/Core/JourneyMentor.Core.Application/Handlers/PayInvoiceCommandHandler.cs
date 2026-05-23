using MediatR;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Events;
using JourneyMentor.Core.Domain.Models;

namespace JourneyMentor.Core.Application.Handlers;

public class PayInvoiceCommandHandler : IRequestHandler<PayInvoiceCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IDomainEventService _domainEventService;
    private readonly IApplicationDbContext _context;

    public PayInvoiceCommandHandler(IInvoiceRepository invoiceRepository, IDomainEventService domainEventService, IApplicationDbContext context)
    {
        _invoiceRepository = invoiceRepository;
        _domainEventService = domainEventService;
        _context = context;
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
        await _domainEventService.Publish(new PaymentReceivedEvent(invoice.Id, invoice.Amount));
        await _context.SaveChangesAsync(cancellationToken);
    }
}
