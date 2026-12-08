using exam_system.Features.Quizzes.AdminUnpublishQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators
{
    public sealed record UnpublishQuizOrchestrator(Guid QuizId)
        : IRequest<RequestResponse<UnpublishQuizResultDto>>;
}
