using exam_system.Domain.Entities.Questions;
using exam_system.Features.Questions.DeleteQuestion.Commands;
using exam_system.Features.Questions.GetQuestionModificationState.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.Handlers
{
    internal class DeleteQuestionCommandHandler : IRequestHandler<DeleteQuestionCommand, RequestResponse>
    {
        private readonly IGenericRepository<Question> _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        public DeleteQuestionCommandHandler(IGenericRepository<Question> repository,IUnitOfWork unitOfWork,IMediator mediator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }
        public async Task<RequestResponse> Handle(DeleteQuestionCommand request, CancellationToken cancellationToken)
        {
            var state = await _mediator.Send(new GetQuestionModificationStateQuery(request.QuestionId),cancellationToken);

            if (!state.Success)
            {
                return RequestResponse.Fail(state.Errors.ToArray());
            }

            if (state.Data.IsLocked)
            {
                return RequestResponse.Fail(Error.Conflict("Question.Locked","Question cannot be deleted because it is used " +"by a published or previously attempted quiz."));
            }

            var question = await _repository.GetByIdAsync(request.QuestionId,cancellationToken);

            if (question is null)
            {
                return RequestResponse.Fail(Error.NotFound("Question.NotFound","Question was not found."));
            }

            _repository.Delete(question);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return RequestResponse.Ok();
        }
    }
}
