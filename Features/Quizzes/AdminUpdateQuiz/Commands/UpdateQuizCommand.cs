using exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public sealed record UpdateQuizCommand(
    Guid DiplomaId,
    Guid QuizId,
    UpdatedQuizSettingsRequestDto UpdatedQuizSettingsRequestDto)
    : IRequest<RequestResponse<UpdatedQuizSettingsResponseDto>>;
