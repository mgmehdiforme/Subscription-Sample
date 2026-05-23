using MediatR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using JourneyMentor.Core.Application.Commands;
using JourneyMentor.Core.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace JourneyMentor.Application.Services.Services;

public class BillingCycleBackgroundService : BackgroundService
{
    private readonly ILogger<BillingCycleBackgroundService> _logger;
    private readonly IServiceProvider _serviceProvider; // Use IServiceProvider to resolve scoped services

    public BillingCycleBackgroundService(ILogger<BillingCycleBackgroundService> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Billing Cycle Background Service is starting.");

        stoppingToken.Register(() => _logger.LogInformation("Billing Cycle Background Service is stopping."));

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Billing Cycle Background Service is doing work: {time}", DateTimeOffset.Now);

            using (var scope = _serviceProvider.CreateScope())
            {
                var subscriptionRepository = scope.ServiceProvider.GetRequiredService<ISubscriptionRepository>();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                // In a real application, you would fetch all active subscriptions
                // For now, this is a placeholder. Logic for generating invoices needs to be added here.

                // Example: Generate an invoice for an arbitrary subscription if it exists
                // var subscriptions = await subscriptionRepository.GetAllActiveSubscriptions(stoppingToken);
                // foreach (var subscription in subscriptions)
                // {
                //     await mediator.Send(new GenerateInvoiceCommand(subscription.Id), stoppingToken);
                // }
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // Run every minute for testing
        }

        _logger.LogInformation("Billing Cycle Background Service has stopped.");
    }
}
