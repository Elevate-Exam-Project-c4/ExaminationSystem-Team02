using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands
{
    public sealed record FinalizeExpiredQuizAttemptsCommand(Guid QuizId)
        : ISerializableTransaction<RequestResponse<int>>;
}
