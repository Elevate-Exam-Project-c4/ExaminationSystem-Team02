using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Commands
{
    public sealed record UpdateQuizPublishedCommand(Guid quizId)
         : ICommand<RequestResponse<Guid>>;

}
