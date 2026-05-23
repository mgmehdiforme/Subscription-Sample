using JourneyMentor.Core.Domain.Models;

namespace JourneyMentor.Core.Application.Interfaces;

public interface IInvoiceRepository
{
    Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default);
}
