using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators
{
    public sealed class UnpublishQuizOrchestratorHandler(IMediator mediator)
        : IRequestHandler<UnpublishQuizOrchestrator, RequestResponse<UnpublishQuizResultDto>>
    {
        public async Task<RequestResponse<UnpublishQuizResultDto>> Handle(
            UnpublishQuizOrchestrator request,
            CancellationToken cancellationToken)
        {
            var finalizationResult = await mediator.Send(
                new FinalizeExpiredQuizAttemptsCommand(request.QuizId),
                cancellationToken);

            if (!finalizationResult.Success)
                return RequestResponse<UnpublishQuizResultDto>.Fail(finalizationResult.Errors.ToArray());

            var unpublishResult = await mediator.Send(
                new UpdateQuizUnpublishedCommand(request.QuizId),
                cancellationToken);

            if (!unpublishResult.Success)
                return RequestResponse<UnpublishQuizResultDto>.Fail(unpublishResult.Errors.ToArray());

            return RequestResponse<UnpublishQuizResultDto>.Ok(
                new UnpublishQuizResultDto(
                    unpublishResult.Data,
                    Published: false,
                    FinalizedAttempts: finalizationResult.Data));
        }
    }

}
