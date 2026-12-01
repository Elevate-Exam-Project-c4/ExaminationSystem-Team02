using exam_system.Domain.Entities.Questions;
using exam_system.Features.Questions.GetQuestionModificationState.Queries;
using exam_system.Features.Questions.UpdateQuestion.Commands;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Questions.UpdateQuestion.Handlers
{
    public class UpdateQuestionCommandHandler : IRequestHandler<UpdateQuestionCommand, RequestResponse>
    {
        private readonly IGenericRepository<Question> _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        public UpdateQuestionCommandHandler(IGenericRepository<Question> repository,IUnitOfWork unitOfWork,IMediator mediator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }
        public async Task<RequestResponse> Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
        {
            var state = await _mediator.Send(new GetQuestionModificationStateQuery(request.Id),cancellationToken);

            if (!state.Success)
            {
                return RequestResponse.Fail(state.Errors.ToArray());
            }

            if (state.Data.IsLocked)
            {
                return RequestResponse.Fail(Error.Conflict("Question.Locked",
                        "Question cannot be modified because it is " +
                        "used by a published or previously attempted quiz."));
            }

            var question = await _repository.GetByIdAsync(request.Id,cancellationToken);
            if (question is null)
            {
                return RequestResponse.Fail(Error.NotFound("Question.NotFound","Question was not found."));
            }
            question.QuestionText = request.QuestionText!.Trim();

            question.Explanation =
                string.IsNullOrWhiteSpace(request.Explanation)? null :request.Explanation.Trim();

            question.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.CompleteAsync(cancellationToken);
            return RequestResponse.Ok();
        }
    }
}
