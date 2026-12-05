using exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;
using exam_system.Features.Quizzes.AdminQuizReadiness.Services;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminQuizReadiness.Queries;

public sealed class GetQuizReadinessQueryHandler(
    QuizReadinessSnapshotReader snapshotReader,
    QuizReadinessValidator readinessValidator)
    : IRequestHandler<GetQuizReadinessQuery, RequestResponse<ReadinessResultDto?>>
{
    public async Task<RequestResponse<ReadinessResultDto?>> Handle(
        GetQuizReadinessQuery request,
        CancellationToken cancellationToken)
    {
        var snapshot = await snapshotReader.LoadAsync(
            request.QuizId,
            cancellationToken);

        if (snapshot is null)
        {
            return RequestResponse<ReadinessResultDto?>.Ok(null);
        }

        return RequestResponse<ReadinessResultDto?>.Ok(
            readinessValidator.Validate(snapshot));
    }
}
