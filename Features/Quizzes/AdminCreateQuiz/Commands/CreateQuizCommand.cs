using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands;

public sealed record CreateQuizCommand(
    Guid DiplomaId,
    QuizSettingsRequestDto Settings)
    : ICommand<RequestResponse<Guid>>;
