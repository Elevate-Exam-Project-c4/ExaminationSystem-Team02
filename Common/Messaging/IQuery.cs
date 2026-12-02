using exam_system.Features.Shared;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Common.Messaging;

public interface IQuery<out TResponse> : IRequest<TResponse> 
    where TResponse : RequestResponse
{
}

public interface IQueryHandler<in TRequest, TResponse> 
    : IRequestHandler<TRequest, TResponse> 
    where TRequest : IQuery<TResponse> 
    where TResponse : RequestResponse
{

}