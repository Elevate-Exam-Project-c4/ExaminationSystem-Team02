using exam_system.Common.Behaviors;
using exam_system.Common.Messaging;
using exam_system.Features.Questions.DeleteQuestion.Commands;
using exam_system.Features.Questions.GetQuestionModificationState.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.Orchestrators
{
    public record DeleteQuestionOrchestrator(Guid QuestionId) : ITransaction<RequestResponse>;

    public class DeleteQuestionOrchestratorHandler : ITransactionHandler<DeleteQuestionOrchestrator, RequestResponse>
    {
        private readonly IMediator _mediator;
        public DeleteQuestionOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse> Handle(DeleteQuestionOrchestrator request, CancellationToken cancellationToken)
        {
            // Validate deletion eligibility before detaching any relationships.
            // This is the authoritative business guard for question deletion.
            // The guard and deletion steps must be protected by
            // the agreed concurrency strategy.
            var state = await _mediator.Send(new GetQuestionModificationStateQuery(request.QuestionId),cancellationToken);
            if (!state.Success)
            {
                return RequestResponse.Fail(state.Errors.ToArray());
            }
            if (state.Data.IsLocked)
            {
                return RequestResponse.Fail(Error.Conflict("Question.Locked","Question cannot be deleted because it is used " +"by a published or previously attempted quiz."));
            }

            var detachQuizzesResult = await _mediator.Send(new DetachQuestionFromQuizzesCommand(request.QuestionId), cancellationToken);
            if (!detachQuizzesResult.Success)
            {
                return detachQuizzesResult;
            }

            var detachOptionsResult = await _mediator.Send(new DetachQuestionOptionsCommand(request.QuestionId),cancellationToken);
            if (!detachOptionsResult.Success)
            {
                return detachOptionsResult;
            }

            var deleteResult = await _mediator.Send(new DeleteQuestionCommand(request.QuestionId), cancellationToken);
            return deleteResult;
        }
    }
}
