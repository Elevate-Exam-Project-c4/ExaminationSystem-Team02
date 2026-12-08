using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Queries;

public sealed record EnsureQuizTitleIsAvailableForUpdateQuery(
    Guid DiplomaId,
    Guid QuizId,
    string Title)
    : IQuery<RequestResponse>;
