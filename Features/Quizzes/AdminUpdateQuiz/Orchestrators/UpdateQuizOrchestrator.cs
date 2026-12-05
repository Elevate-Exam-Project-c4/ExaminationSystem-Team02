using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Orchestrators;

public sealed record UpdateQuizOrchestrator(
    Guid DiplomaId,
    Guid QuizId,
    UpdatedQuizSettingsRequestDto Settings)
    : ITransaction<RequestResponse<Guid>>;
