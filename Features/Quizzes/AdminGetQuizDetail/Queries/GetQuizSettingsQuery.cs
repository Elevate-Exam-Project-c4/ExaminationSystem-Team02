using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Queries
{
    public sealed record GetQuizSettingsQuery(Guid DiplomaId, Guid QuizId)
        : IRequest<RequestResponse<QuizSettingsResponseDto?>>;
}
