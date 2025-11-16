using System;
using System.Threading;
using System.Threading.Tasks;
using Cortex.Mediator.Pipeline;
using eventgo_platform.Shared.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace eventgo_platform.Shared.Application.Behaviors;

public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : not null
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TRequest> _logger;

    public TransactionBehavior(IUnitOfWork unitOfWork, ILogger<TRequest> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_unitOfWork.HasActiveTransaction)
        {
            return await next();
        }

        await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var response = await next();
            await _unitOfWork.CommitTransactionAsync(transaction, cancellationToken);
            return response;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(transaction, cancellationToken);
            _logger.LogError(ex, "Transaction failed for request {Request}", typeof(TRequest).Name);
            throw;
        }
    }
}
