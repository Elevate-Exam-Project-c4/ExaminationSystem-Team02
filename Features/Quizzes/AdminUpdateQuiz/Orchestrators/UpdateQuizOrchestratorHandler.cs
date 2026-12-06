using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Orchestrators;

public sealed class UpdateQuizOrchestratorHandler(IMediator mediator)
    : ITransactionHandler<UpdateQuizOrchestrator, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        UpdateQuizOrchestrator request,
        CancellationToken cancellationToken)
    {
        var quizResult = await mediator.Send(
            new EnsureQuizExistsQuery(request.DiplomaId, request.QuizId),
            cancellationToken);
        if (!quizResult.Success)
            return quizResult.Errors.ToArray();

        var settingsResult = await mediator.Send(
            new EnsureQuizSettingsCanBeUpdatedQuery(
                request.QuizId,
                request.StartDate,
                request.EndDate,
                request.DurationMinutes,
                request.PassScore,
                request.MaxAttempts),
            cancellationToken);
        if (!settingsResult.Success)
            return settingsResult.Errors.ToArray();

        var titleResult = await mediator.Send(
            new EnsureQuizTitleIsAvailableForUpdateQuery(
                request.DiplomaId, request.QuizId, request.Title),
            cancellationToken);
        if (!titleResult.Success)
            return titleResult.Errors.ToArray();

        return await mediator.Send(
            new UpdateQuizCommand(
                request.DiplomaId,
                request.QuizId,
                request.Title,
                request.Instructions,
                request.StartDate,
                request.EndDate,
                request.DurationMinutes,
                request.PassScore,
                request.MaxAttempts),
            cancellationToken);
    }
}
