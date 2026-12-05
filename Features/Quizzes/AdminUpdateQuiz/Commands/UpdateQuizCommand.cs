using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public sealed record UpdateQuizCommand(
    Guid DiplomaId,
    Guid QuizId,
    UpdatedQuizSettingsRequestDto Settings)
    : ICommand<RequestResponse<Guid>>;
