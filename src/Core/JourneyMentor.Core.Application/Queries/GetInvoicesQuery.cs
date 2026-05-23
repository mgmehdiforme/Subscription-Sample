using MediatR;
using JourneyMentor.Core.Application.Dtos;

namespace JourneyMentor.Core.Application.Queries;

public record GetInvoicesQuery(Guid CustomerId) : IRequest<IEnumerable<InvoiceDto>>;
