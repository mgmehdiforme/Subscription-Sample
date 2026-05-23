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

    public PayInvoiceCommandHandler(IInvoiceRepository invoiceRepository, IDomainEventService domainEventService)
    {
        _invoiceRepository = invoiceRepository;
        _domainEventService = domainEventService;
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

        // In a real app, you would save all changes within a transaction
        // await _invoiceRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
    }
}
