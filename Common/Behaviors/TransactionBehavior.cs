using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.Context;
using MediatR;

namespace exam_system.Common.Behaviors;

public class TransactionBehavior<TRequest, TResponse> 
    : IPipelineBehavior<TRequest, TResponse>
        where TRequest : ITransaction<TResponse>
        where TResponse : RequestResponse, IRequestResponse<TResponse>
{
    private readonly AppDbContext _dbContext;
    private readonly ITransactionContext _transcationContext;

    public TransactionBehavior(AppDbContext dbContext, ITransactionContext transactionContext)
    {
        _dbContext = dbContext;
        _transcationContext = transactionContext;
    }
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {

        if (_dbContext.Database.CurrentTransaction is not null)
        {
            return await next();
        }

        await using var transaction =
            await _dbContext.Database
                .BeginTransactionAsync(cancellationToken);

        _transcationContext.HasActiveTransaction = true;

        try
        {
            var response = await next();

            if (response is not RequestResponse result)
            {
                throw new InvalidOperationException(
                    "Transactional requests must return RequestResponse.");
            }

            if (!result.Success)
            {
                await transaction.RollbackAsync(
                    CancellationToken.None);

                _dbContext.ChangeTracker.Clear();

                return response;
            }
            await transaction.CommitAsync(
                cancellationToken);

            return response;
        }
        catch
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            _dbContext.ChangeTracker.Clear();

            throw;
        }
        finally
        {
            _transcationContext.HasActiveTransaction = false;
        }

    }
}
