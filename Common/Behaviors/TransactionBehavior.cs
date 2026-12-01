using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.Context;
using MediatR;

namespace exam_system.Common.Behaviors
{
    public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    {
        private readonly AppDbContext _dbContext;

        public TransactionBehavior(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (request is not ITransactionalRequest)
            {
                return await next();
            }

            if (_dbContext.Database.CurrentTransaction is not null)
            {
                return await next();
            }

            await using var transaction =
                await _dbContext.Database
                    .BeginTransactionAsync(cancellationToken);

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
        }
    }
}
