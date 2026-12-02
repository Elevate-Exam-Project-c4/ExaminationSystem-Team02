using exam_system.Features.Shared;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Common.Messaging;

public interface ICommand <out TResponse> 
    : IRequest<TResponse> 
    where TResponse : RequestResponse
{
}

public interface ICommandHandler<in TRequest, TResponse> 
    : IRequestHandler<TRequest, TResponse> 
    where TRequest : ICommand<TResponse>
    where TResponse : RequestResponse
{

}