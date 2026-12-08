using exam_system.Common.Enums.Attempt;
using exam_system.Common.Enums.Quiz;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands
{
    public sealed class UpdateQuizUnpublishedCommandHandler(
       IGenericRepository<Quiz> quizRepository,
       IGenericRepository<QuizAttempt> attemptRepository,
       IUnitOfWork unitOfWork)
       : ITransactionHandler<UpdateQuizUnpublishedCommand, RequestResponse<Guid>>
    {
        public async Task<RequestResponse<Guid>> Handle(
            UpdateQuizUnpublishedCommand request,
            CancellationToken cancellationToken)
        {
            var quiz = await quizRepository.GetAll()
                .AsTracking()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(item => item.Id == request.QuizId
                    && !item.IsDeleted
                    && !item.Diploma.IsDeleted,
                    cancellationToken);

            if (quiz is null)
            {
                return RequestResponse<Guid>.Fail(
                    Error.NotFound("Quiz.NotFound", "Quiz not found."));
            }

            if (quiz.Status == QuizStatus.Draft)
                return RequestResponse<Guid>.Ok(quiz.Id);

            var hasActiveAttempt = await attemptRepository.GetAll()
                .IgnoreQueryFilters()
                .AnyAsync(attempt => attempt.QuizId == request.QuizId
                    && !attempt.IsDeleted
                    && attempt.Status == AttemptStatus.InProgress,
                    cancellationToken);

            if (hasActiveAttempt)
            {
                return RequestResponse<Guid>.Fail(
                    Error.Conflict(
                        "Quiz.ActiveAttempts",
                        "Quiz cannot be unpublished while a student attempt is in progress."));
            }

            quiz.Status = QuizStatus.Draft;
            quiz.UpdatedAt = DateTime.UtcNow;
            quizRepository.Update(quiz);

            if (await unitOfWork.CompleteAsync(cancellationToken) <= 0)
            {
                return RequestResponse<Guid>.Fail(
                    Error.Failure("Quiz.UnpublishFailed", "Failed to unpublish quiz."));
            }

            // Keep PublishedAt as lifecycle history so a closed quiz cannot be reopened by rescheduling.
            return RequestResponse<Guid>.Ok(quiz.Id);
        }
    }

}
