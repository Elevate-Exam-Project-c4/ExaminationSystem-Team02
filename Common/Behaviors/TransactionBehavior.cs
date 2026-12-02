using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Common.Behaviors
{
    public class TransactionBehavior<TRequest, TResponse> (IUnitOfWork uow, ITransactionContext transactionContext)
        : IPipelineBehavior<TRequest, TResponse>
            where TRequest : ITransaction<TResponse>
            where TResponse : RequestResponse, IRequestResponse<TResponse>
    {
        public async Task<TResponse> Handle(
            TRequest request, 
            RequestHandlerDelegate<TResponse> next, 
            CancellationToken cancellationToken)
        }
        
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {

            transactionContext.HasActiveTransaction = true;
            await uow.BeginTransactionAsync(cancellationToken);

            

            _transcationContext.HasActiveTransaction = true;

            try
            {
                var response = await next();

                if (!response.Success)
                {
                    await uow.RollbackAsync(cancellationToken);

                    return response;
                }
                await uow.CommitAsync(cancellationToken);

                return response;
            finally
            {
                transactionContext.HasActiveTransaction = false;
            }

            }
            

               
        }
    }
}
