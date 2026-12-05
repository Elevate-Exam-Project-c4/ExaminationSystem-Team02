using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Queries;

public sealed record EnsureDiplomaExistsQuery(Guid DiplomaId) : IQuery<RequestResponse>;
