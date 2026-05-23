using Microsoft.EntityFrameworkCore;
using JourneyMentor.Core.Domain.Models;
using System.Threading;
using System.Threading.Tasks;

namespace JourneyMentor.Core.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Customer> Customers { get; }
    DbSet<Subscription> Subscriptions { get; }
    DbSet<Invoice> Invoices { get; }
    DbSet<OutboxMessage> OutboxMessages { get; }
    DbSet<ProcessedCommand> ProcessedCommands { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
