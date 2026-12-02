using exam_system.Domain.Entities.Questions;
using exam_system.Features.Questions.DeleteQuestion.Commands;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.Handlers
{
    internal class DeleteQuestionCommandHandler : IRequestHandler<DeleteQuestionCommand, RequestResponse>
    {
        private readonly IGenericRepository<Question> _repository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteQuestionCommandHandler(IGenericRepository<Question> repository,IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse> Handle(DeleteQuestionCommand request, CancellationToken cancellationToken)
        {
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
