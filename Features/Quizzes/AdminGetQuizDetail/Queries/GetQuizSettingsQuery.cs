using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Queries
{
    public sealed record GetQuizSettingsQuery(Guid DiplomaId, Guid QuizId)
        : IQuery<RequestResponse<QuizSettingsResponseDto?>>;
}
