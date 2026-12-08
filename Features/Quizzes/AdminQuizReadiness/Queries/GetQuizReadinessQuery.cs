using exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminQuizReadiness.Queries;

public sealed record GetQuizReadinessQuery(Guid QuizId)
    : IRequest<RequestResponse<ReadinessResultDto?>>;
