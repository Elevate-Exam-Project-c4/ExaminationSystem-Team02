using exam_system.Domain.Entities.Questions;
using exam_system.Features.Questions.DeleteQuestion.Commands;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Questions.DeleteQuestion.Handlers
{
    internal class DetachQuestionFromQuizzesCommandHandler : IRequestHandler<DetachQuestionFromQuizzesCommand, RequestResponse>
    {
        private readonly IGenericRepository<QuizQuestion> _repository;
        private readonly IUnitOfWork _unitOfWork;
        public DetachQuestionFromQuizzesCommandHandler(IGenericRepository<QuizQuestion> repository,IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse> Handle(DetachQuestionFromQuizzesCommand request, CancellationToken cancellationToken)
        {
            var links = await _repository
            .GetAllAsync(withNoTracking: false,cancellationToken: cancellationToken)
            .Where(x => x.QuestionId == request.QuestionId)
            .ToListAsync(cancellationToken);

            if (links.Count == 0)
            {
                return RequestResponse.Ok();
            }

            foreach (var link in links)
            {
                _repository.Delete(link);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            return RequestResponse.Ok();
        }
    }
}
