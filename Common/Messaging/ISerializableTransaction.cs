using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Common.Messaging;

public interface ISerializableTransaction<out TResponse>
    : ITransaction<TResponse>
    where TResponse : RequestResponse
{
}