using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Commands
{
    public sealed record class PublishQuizCommand(Guid quizId)
        : IRequest<RequestResponse<PublishQuizResultDto>>;
}
