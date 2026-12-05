using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Queries;

public sealed record EnsureQuizSettingsCanBeUpdatedQuery(
    Guid QuizId,
    UpdatedQuizSettingsRequestDto Settings)
    : IQuery<RequestResponse>;
