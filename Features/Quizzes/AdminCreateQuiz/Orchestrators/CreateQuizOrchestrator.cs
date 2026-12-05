using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;

public sealed record CreateQuizOrchestrator(Guid DiplomaId, QuizSettingsRequestDto Settings)
    : ITransaction<RequestResponse<Guid>>;
