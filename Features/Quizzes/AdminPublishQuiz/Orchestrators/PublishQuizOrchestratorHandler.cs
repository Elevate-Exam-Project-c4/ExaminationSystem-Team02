using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;
using exam_system.Features.Quizzes.AdminQuizReadiness.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators
{
    public sealed class PublishQuizOrchestratorHandler(IMediator mediator)
       : ITransactionHandler<PublishQuizOrchestrator, RequestResponse<PublishQuizResultDto>>
    {
        public async Task<RequestResponse<PublishQuizResultDto>> Handle(
            PublishQuizOrchestrator request,
            CancellationToken cancellationToken)
        {
            var readinessResult = await mediator.Send(
                new GetQuizReadinessQuery(request.QuizId),
                cancellationToken);

            if (!readinessResult.Success)
                return RequestResponse<PublishQuizResultDto>.Fail(readinessResult.Errors.ToArray());

            var readiness = readinessResult.Data;
            if (!readiness.IsReady)
            {
                var result = new PublishQuizResultDto(request.QuizId, false, readiness);
                return RequestResponse<PublishQuizResultDto>.Fail(
                    Error.Conflict(
                        "Quiz.NotReady",
                        "Resolve the failed readiness checks before publishing.",
                        details: result));
            }

            var publishResult = await mediator.Send(
                new UpdateQuizPublishedCommand(request.QuizId),
                cancellationToken);

            if (!publishResult.Success)
                return RequestResponse<PublishQuizResultDto>.Fail(publishResult.Errors.ToArray());

            return RequestResponse<PublishQuizResultDto>.Ok(
                new PublishQuizResultDto(publishResult.Data, true, readiness));
        }
    }
}