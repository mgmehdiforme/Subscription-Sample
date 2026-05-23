using MediatR;
using JourneyMentor.Core.Application.Queries;
using JourneyMentor.Core.Application.Dtos;

namespace JourneyMentor.Core.Application.Handlers;

public class GetInvoicesQueryHandler : IRequestHandler<GetInvoicesQuery, IEnumerable<InvoiceDto>>
{
    // In a real application, you would inject a DbContext or a specific read-only repository
    // private readonly IApplicationDbContext _context;

    // public GetInvoicesQueryHandler(IApplicationDbContext context)
    // {
    //     _context = context;
    // }

    public Task<IEnumerable<InvoiceDto>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        // In a real application, you would query the database directly
        // For now, returning an empty list
        return Task.FromResult(Enumerable.Empty<InvoiceDto>());
    }
}
