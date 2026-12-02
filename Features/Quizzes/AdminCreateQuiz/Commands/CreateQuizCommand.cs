using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands
{
    public sealed record class CreateQuizCommand(
        Guid diplomaId,
        QuizSettingsRequestDto quizSettingsRequestDto)
        : IRequest<RequestResponse<QuizSettingsResponseDto>>;

}
