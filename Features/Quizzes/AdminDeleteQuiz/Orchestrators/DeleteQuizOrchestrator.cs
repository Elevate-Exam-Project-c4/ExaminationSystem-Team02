
using exam_system.Common.Enums.Quiz;
using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Orchestrators
{
    public sealed record DeleteQuizOrchestrator(Guid QuizId)
        : ISerializableTransaction<RequestResponse>;

    public sealed class DeleteQuizOrchestratorHandler
        : ITransactionHandler<DeleteQuizOrchestrator, RequestResponse>
    {
        private readonly IMediator _mediator;

        public DeleteQuizOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse> Handle(
            DeleteQuizOrchestrator request,
            CancellationToken cancellationToken)
        {
            var quizResult = await _mediator.Send(
                new GetQuizForDeletionQuery(request.QuizId),
                cancellationToken);

            if (!quizResult.Success)
                return quizResult.Errors.ToArray();

            var quiz = quizResult.Data;

            if (quiz.Status != QuizStatus.Draft)
            {
                return Error.Conflict(
                    "Quiz.Published",
                    "Published quiz must be unpublished before deletion.");
            }

            var activeAttemptsResult = await _mediator.Send(
             new HasActiveQuizAttemptsQuery(request.QuizId),
             cancellationToken);

            if (!activeAttemptsResult.Success)
                return activeAttemptsResult.Errors.ToArray();

            if (activeAttemptsResult.Data)
            {
                return Error.Conflict(
                    "Quiz.ActiveAttempts",
                    "Quiz cannot be deleted while a student attempt is in progress.");
            }

            var detachResult = await _mediator.Send(
             new ConfigureQuizQuestionsCommand(
                 request.QuizId,
                 new Dictionary<Guid, int>()),
             cancellationToken);

            if (!detachResult.Success)
                return detachResult.Errors.ToArray();

            return await _mediator.Send(
                new DeleteQuizCommand(request.QuizId),
                cancellationToken);
        }
    }
}
