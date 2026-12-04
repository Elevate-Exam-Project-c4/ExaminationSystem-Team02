using exam_system.Common.Messaging;
using exam_system.Features.Diplomas.GetDiplomaDetail.Validators;
using exam_system.Features.Diplomas.GetDiplomaDetail.Commands;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators;

/// <summary>
/// Owns the whole flow and every business rule of the diploma detail view:
/// finalize expired attempts, load each piece through its own single-repository query,
/// then derive availability and start/resume eligibility with <see cref="QuizAccessPolicy"/>.
/// One transaction, so the reads see exactly what was finalized.
/// </summary>
public sealed record GetDiplomaDetailOrchestrator(Guid DiplomaId, Guid StudentId)
    : ITransaction<RequestResponse<DiplomaDetailDto>>;

public sealed class GetDiplomaDetailOrchestratorHandler(
    IMediator mediator,
    TimeProvider clock)
    : ITransactionHandler<GetDiplomaDetailOrchestrator, RequestResponse<DiplomaDetailDto>>
{
    public async Task<RequestResponse<DiplomaDetailDto>> Handle(
        GetDiplomaDetailOrchestrator request,
        CancellationToken ct)
    {
        // One instant for every step of the request.
        var now = clock.GetUtcNow().UtcDateTime;

        // 1) Finalize expired attempts of the diploma's published quizzes.
        var finalized = await mediator.Send(new FinalizeExpiredAttemptsCommand(request.DiplomaId, now), ct);
        if (!finalized.Success)
            return Fail(finalized);

        // 2) Diploma must exist and not be soft-deleted.
        var diplomaResult = await mediator.Send(new GetVisibleDiplomaQuery(request.DiplomaId), ct);
        if (!diplomaResult.Success)
            return Fail(diplomaResult);
        var diploma = diplomaResult.Data;

        // 3) Published quizzes; none => same 404 (hide the diploma from students).
        var quizzesResult = await mediator.Send(new GetPublishedQuizzesByDiplomaQuery(request.DiplomaId), ct);
        if (!quizzesResult.Success)
            return Fail(quizzesResult);
        var quizzes = quizzesResult.Data;
        if (quizzes.Count == 0)
            return NotFound();

        var quizIds = quizzes.Select(q => q.Id).ToList();

        // 4) Supporting data, one query each.
        var countsResult = await mediator.Send(new GetQuizQuestionCountsQuery(quizIds), ct);
        if (!countsResult.Success)
            return Fail(countsResult);

        var statsResult = await mediator.Send(new GetStudentQuizAttemptStatsQuery(request.StudentId, quizIds), ct);
        if (!statsResult.Success)
            return Fail(statsResult);

        var activeResult = await mediator.Send(new GetStudentActiveAttemptQuery(request.StudentId, now), ct);
        if (!activeResult.Success)
            return Fail(activeResult);

        var enrolledResult = await mediator.Send(new IsStudentEnrolledQuery(request.DiplomaId, request.StudentId), ct);
        if (!enrolledResult.Success)
            return Fail(enrolledResult);

        var busyQuizzesResult = await mediator.Send(new GetQuizIdsWithActiveAttemptsQuery(quizIds, now), ct);
        if (!busyQuizzesResult.Success)
            return Fail(busyQuizzesResult);

        var questionCounts = countsResult.Data.ToDictionary(c => c.QuizId, c => c.Count);
        var statsByQuiz = statsResult.Data.ToDictionary(s => s.QuizId);
        var activeAttempt = activeResult.Data;
        var isEnrolled = enrolledResult.Data;
        var quizzesWithActiveAttempts = busyQuizzesResult.Data.ToHashSet();

        // 5) Derive availability and per-quiz eligibility.
        var items = quizzes.Select(q =>
        {
            statsByQuiz.TryGetValue(q.Id, out var stats);
            var used = stats?.Used ?? 0;
            var remaining = QuizAccessPolicy.RemainingAttempts(q.MaxAttempts, used);

            var availability = QuizAccessPolicy.DeriveAvailability(
                q.StartDate, q.EndDate, now, quizzesWithActiveAttempts.Contains(q.Id));

            var activeOnThis = activeAttempt is not null && activeAttempt.QuizId == q.Id;
            var activeOnOther = activeAttempt is not null && !activeOnThis;

            var access = QuizAccessPolicy.Evaluate(
                availability, isEnrolled, remaining, activeOnThis, activeOnOther);

            return new DiplomaDetailQuizDto(
                q.Id,
                q.Title,
                q.Instructions,
                questionCounts.GetValueOrDefault(q.Id),
                AsUtc(q.StartDate),
                AsUtc(q.EndDate),
                q.DurationMinutes,
                q.PassScore,
                stats?.BestScore,
                q.MaxAttempts,
                used,
                remaining,
                availability,
                access.CanStart,
                access.CanResume,
                activeOnThis ? activeAttempt!.AttemptId : null,
                activeOnThis ? AsUtc(activeAttempt!.Deadline) : null,
                access.BlockedReason);
        }).ToList();

        return RequestResponse<DiplomaDetailDto>.Ok(
            new DiplomaDetailDto(diploma.Id, diploma.Title, diploma.Description, isEnrolled, items));
    }

    private static RequestResponse<DiplomaDetailDto> Fail(RequestResponse failed)
        => RequestResponse<DiplomaDetailDto>.Fail(failed.Errors.ToArray());

    private static RequestResponse<DiplomaDetailDto> NotFound()
        => RequestResponse<DiplomaDetailDto>.Fail(
            Error.NotFound("Diploma.NotFound", "Diploma was not found."));

    // SQL Server datetime2 comes back Kind=Unspecified; values are stored as UTC.
    private static DateTime AsUtc(DateTime value)
        => DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
