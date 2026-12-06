using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Queries;

public sealed record EnsureQuizTitleIsAvailableQuery(Guid DiplomaId, string Title)
    : IQuery<RequestResponse>;
