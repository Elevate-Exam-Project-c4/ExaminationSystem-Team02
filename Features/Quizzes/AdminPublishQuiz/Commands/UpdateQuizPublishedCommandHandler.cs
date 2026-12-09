using exam_system.Common.Enums.Quiz;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Commands
{
    public sealed class UpdateQuizPublishedCommandHandler(
           IGenericRepository<Quiz> quizRepository,
          IUnitOfWork unitOfWork
         ) : ICommandHandler<UpdateQuizPublishedCommand, RequestResponse<Guid>>
    {
        public async Task<RequestResponse<Guid>> Handle(
      UpdateQuizPublishedCommand request,
       CancellationToken cancellationToken)
        {
            var quiz = await quizRepository.GetAll()
                .AsTracking()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(item => item.Id == request.quizId
                    && !item.IsDeleted
                    && !item.Diploma.IsDeleted,
                    cancellationToken);

            if (quiz is null)
            {
                return RequestResponse<Guid>.Fail(
                    Error.NotFound("Quiz.NotFound", "Quiz not found."));
            }

            if (quiz.Status == QuizStatus.Published)
                return RequestResponse<Guid>.Ok(quiz.Id);

            quiz.Status = QuizStatus.Published;
            quiz.PublishedAt = DateTime.UtcNow;
            quizRepository.Update(quiz);

            if (await unitOfWork.CompleteAsync(cancellationToken) <= 0)
            {
                return RequestResponse<Guid>.Fail(
                    Error.Failure("Quiz.PublishFailed", "Failed to publish quiz."));
            }

            return RequestResponse<Guid>.Ok(quiz.Id);
        }
    }

}