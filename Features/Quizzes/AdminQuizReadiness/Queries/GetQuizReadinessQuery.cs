using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminQuizReadiness.Queries;

public sealed record GetQuizReadinessQuery(Guid QuizId)
    : IQuery<RequestResponse<ReadinessResultDto>>;
