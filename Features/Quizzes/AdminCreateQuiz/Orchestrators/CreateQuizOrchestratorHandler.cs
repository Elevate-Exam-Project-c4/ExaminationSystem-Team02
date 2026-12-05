using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Quizzes.AdminCreateQuiz.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;

public sealed class CreateQuizOrchestratorHandler(IMediator mediator)
    : ITransactionHandler<CreateQuizOrchestrator, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        CreateQuizOrchestrator request,
        CancellationToken cancellationToken)
    {
        var diplomaResult = await mediator.Send(
            new EnsureDiplomaExistsQuery(request.DiplomaId), cancellationToken);
        if (!diplomaResult.Success)
            return diplomaResult.Errors.ToArray();

        var titleResult = await mediator.Send(
            new EnsureQuizTitleIsAvailableQuery(request.DiplomaId, request.Settings.Title),
            cancellationToken);
        if (!titleResult.Success)
            return titleResult.Errors.ToArray();

        return await mediator.Send(
            new CreateQuizCommand(request.DiplomaId, request.Settings),
            cancellationToken);
    }
}
