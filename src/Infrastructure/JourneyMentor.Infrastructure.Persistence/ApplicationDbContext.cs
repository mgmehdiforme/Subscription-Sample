using Microsoft.EntityFrameworkCore;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;

namespace JourneyMentor.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<OutboxMessage> OutboxMessages { get; set; }
    public DbSet<ProcessedCommand> ProcessedCommands { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasKey(c => c.Id);
        modelBuilder.Entity<Subscription>().HasKey(s => s.Id);
        modelBuilder.Entity<Invoice>().HasKey(i => i.Id);
        modelBuilder.Entity<OutboxMessage>().HasKey(om => om.Id);
        modelBuilder.Entity<ProcessedCommand>().HasKey(pc => pc.Id);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var aggregates = ChangeTracker
            .Entries<JourneyMentor.Core.Domain.Models.AggregateRoot>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToList();

        var domainEvents = aggregates.SelectMany(e => e.DomainEvents).ToList();

        var outboxMessages = domainEvents.Select(domainEvent =>
        {
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                OccurredOn = DateTime.UtcNow,
                Type = domainEvent.GetType().Name,
                Content = Newtonsoft.Json.JsonConvert.SerializeObject(domainEvent, new Newtonsoft.Json.JsonSerializerSettings
                {
                    TypeNameHandling = Newtonsoft.Json.TypeNameHandling.All
                })
            };
            return outboxMessage;
        }).ToList();

        await OutboxMessages.AddRangeAsync(outboxMessages, cancellationToken);

        aggregates.ForEach(e => e.ClearDomainEvents());

        return await base.SaveChangesAsync(cancellationToken);
    }
}
