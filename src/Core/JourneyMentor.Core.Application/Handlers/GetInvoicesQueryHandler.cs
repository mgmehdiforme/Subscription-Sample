using MediatR;
using JourneyMentor.Core.Application.Queries;
using JourneyMentor.Core.Application.Dtos;

namespace JourneyMentor.Core.Application.Handlers;

public class GetInvoicesQueryHandler : IRequestHandler<GetInvoicesQuery, IEnumerable<InvoiceDto>>
{
    private readonly IApplicationDbContext _context;

    public GetInvoicesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<InvoiceDto>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        var invoices = await _context.Invoices
            .AsNoTracking()
            .Where(i => i.Subscription.CustomerId == request.CustomerId)
            .Select(i => new InvoiceDto
            {
                Id = i.Id,
                SubscriptionId = i.SubscriptionId,
                Amount = i.Amount,
                Status = i.Status.ToString()
            })
            .ToListAsync(cancellationToken);

        return invoices;
    }
}
