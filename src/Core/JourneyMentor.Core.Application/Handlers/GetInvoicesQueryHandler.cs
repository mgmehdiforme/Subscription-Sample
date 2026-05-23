using MediatR;
using JourneyMentor.Core.Application.Queries;
using JourneyMentor.Core.Application.Dtos;

using JourneyMentor.Core.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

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
        var subscriptionIds = await _context.Subscriptions
            .AsNoTracking()
            .Where(s => s.CustomerId == request.CustomerId)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var invoices = await _context.Invoices
            .AsNoTracking()
            .Where(i => subscriptionIds.Contains(i.SubscriptionId))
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
