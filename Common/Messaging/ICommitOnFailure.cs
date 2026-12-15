using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Common.Messaging;

public interface ICommitOnFailure
{
    bool ShouldCommitOnFailure(RequestResponse response);
}
