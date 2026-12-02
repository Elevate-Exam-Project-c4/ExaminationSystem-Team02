using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Common.Behaviors;

public class SaveChangesBehavior <TRequest, TResponse> (IUnitOfWork uow, ITransactionContext transactionContext): IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICommand<TResponse>
    where TResponse: RequestResponse
{
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var response = await next();

        // If the request is not transactional, just continue to the next behavior or handler
        if (response.Success && !transactionContext.HasActiveTransaction)
        {
            await uow.CompleteAsync(cancellationToken);
        }
        return response;
    }
}
