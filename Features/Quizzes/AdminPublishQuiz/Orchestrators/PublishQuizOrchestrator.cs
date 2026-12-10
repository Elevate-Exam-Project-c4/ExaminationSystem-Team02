using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators
{
    public sealed record PublishQuizOrchestrator(Guid QuizId) :
        ISerializableTransaction<RequestResponse<PublishQuizResultDto>>;

}
