using exam_system.Domain.Entities.Questions;
using exam_system.Features.Questions.CreateQuestion.Commands;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Questions.CreateQuestion.Handlers
{
    public class CreateQuestionCommandHandler : IRequestHandler<CreateQuestionCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<Question> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateQuestionCommandHandler(IGenericRepository<Question> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<Guid>> Handle(CreateQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = new Question
            {
                Id = Guid.NewGuid(),
                QuestionText = request.QuestionText.Trim(),
                Explanation = string.IsNullOrWhiteSpace(request.Explanation) ? null : request.Explanation.Trim()
            };

            await _repository.AddAsync(question, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return RequestResponse<Guid>.Ok(question.Id);
        }
    }
}
