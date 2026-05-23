using MediatR;
using Microsoft.Extensions.Logging;
using JourneyMentor.Core.Application.Interfaces;
using JourneyMentor.Core.Domain.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace JourneyMentor.Core.Application.Behaviors;

public class IdempotencyBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ILogger<IdempotencyBehavior<TRequest, TResponse>> _logger;

    public IdempotencyBehavior(IApplicationDbContext dbContext, ILogger<IdempotencyBehavior<TRequest, TResponse>> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not IIdempotentCommand idempotentCommand)
        {
            return await next();
        }

        var idempotencyKey = idempotentCommand.IdempotencyKey;

        var processedCommand = await _dbContext.ProcessedCommands.FindAsync(new object[] { idempotencyKey }, cancellationToken);
        if (processedCommand != null)
        {
            _logger.LogInformation("Command with idempotency key {IdempotencyKey} has already been processed at {ProcessedOn}. Returning default response.", idempotencyKey, processedCommand.ProcessedOn);
            return default!; // Or throw a specific exception
        }

        var response = await next();

        await _dbContext.ProcessedCommands.AddAsync(new ProcessedCommand
        {
            Id = idempotencyKey,
            ProcessedOn = DateTime.UtcNow
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return response;
    }
}
