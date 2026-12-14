using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.Data.SqlClient;
using System.Data;

namespace exam_system.Common.Behaviors;

public class TransactionBehavior<TRequest, TResponse>(
    IUnitOfWork uow,
    ITransactionContext transactionContext,
    ILogger<TransactionBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
        where TRequest : ITransaction<TResponse>
        where TResponse : RequestResponse,
                          IRequestResponse<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is ISerializableTransaction<TResponse>)
        {
            await uow.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);
        }
        else
        {
            await uow.BeginTransactionAsync(cancellationToken);
        }

        transactionContext.HasActiveTransaction = true;

        try
        {
            var response = await next();

            if (!response.Success &&
                (request is not ICommitOnFailure commitOnFailure ||
                 !commitOnFailure.ShouldCommitOnFailure(response)))
            {
                await uow.RollbackAsync(CancellationToken.None);

                return response;
            }
            await uow.CompleteAsync(cancellationToken);
            await uow.CommitAsync(cancellationToken);

            return response;
        }
        catch (Exception ex) when (IsDeadlock(ex))
        {
            logger.LogWarning(
                ex,
                "Database deadlock detected while executing {RequestName}",
                typeof(TRequest).Name);

            await TryRollbackAsync();

            return TResponse.Fail(
                Error.Conflict(
                    "Concurrency.Deadlock",
                    "A concurrent operation conflicted with this request. Please try again."));
        }
        catch
        {
            await TryRollbackAsync();

            throw;
        }
        finally
        {
            transactionContext.HasActiveTransaction = false;
        }
    }

    private async Task TryRollbackAsync()
    {
        try
        {
            await uow.RollbackAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Transaction rollback failed for {RequestName}",
                typeof(TRequest).Name);
        }
    }

    private static bool IsDeadlock(Exception exception)
    {
        Exception? current = exception;

        while (current is not null)
        {
            if (current is SqlException sqlException &&
                sqlException.Number == 1205)
            {
                return true;
            }

            current = current.InnerException;
        }

        return false;
    }
}