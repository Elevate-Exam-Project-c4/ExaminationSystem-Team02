using exam_system.Common.Enums.Attempt;
using exam_system.Common.Enums.Quiz;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands
{
    public sealed class FinalizeExpiredQuizAttemptsCommandHandler(
        IGenericRepository< Quiz> quizRepo,
        IGenericRepository<QuizAttempt> attemptRepo,
        IAttemptFinalizer attemptFinalizer,
        IUnitOfWork unitOfWork)
        : ITransactionHandler<FinalizeExpiredQuizAttemptsCommand, RequestResponse<int>>
    {
        public async Task<RequestResponse<int>> Handle(
            FinalizeExpiredQuizAttemptsCommand request,
            CancellationToken cancellationToken)
        {
            var quiz = await LoadActiveQuizAsync(request.QuizId, cancellationToken);

            if (quiz is null)
            {
                return RequestResponse<int>.Fail(
                    Error.NotFound("Quiz.NotFound", "Quiz not found."));
            }

            if (quiz.Status != QuizStatus.Published)
                return RequestResponse<int>.Ok(0);

            var now = DateTime.UtcNow;
            var expiredAttempts = await LoadExpiredAttemptsAsync(request.QuizId, now, cancellationToken);

            if (expiredAttempts.Count == 0)
                return RequestResponse<int>.Ok(0);

            foreach (var attempt in expiredAttempts)
                attemptFinalizer.FinalizeAsTimedOut(attempt, now);

            if (await unitOfWork.CompleteAsync(cancellationToken) <= 0)
            {
                return RequestResponse<int>.Fail(
                    Error.Failure(
                        "Quiz.ExpiredAttemptsFinalizationFailed",
                        "Failed to finalize expired quiz attempts."));
            }

            return RequestResponse<int>.Ok(expiredAttempts.Count);
        }

        private Task<ActiveQuizState?> LoadActiveQuizAsync(
            Guid quizId,
            CancellationToken cancellationToken)
        {
            return quizRepo.GetAll()
                .IgnoreQueryFilters()
                .Where(item => item.Id == quizId
                    && !item.IsDeleted
                    && !item.Diploma.IsDeleted)
                .Select(item => new ActiveQuizState(item.Id, item.Status))
                .SingleOrDefaultAsync(cancellationToken);
        }

        private sealed record ActiveQuizState(Guid Id, QuizStatus Status);

        private Task<List<QuizAttempt>> LoadExpiredAttemptsAsync(
            Guid quizId,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var expiredAttemptsQuery =
                from attempt in attemptRepo.GetAll()
                    .IgnoreQueryFilters()
                    .AsTracking()
                    .AsSplitQuery()
                where attempt.QuizId == quizId
                    && !attempt.IsDeleted
                    && attempt.Status == AttemptStatus.InProgress
                    && attempt.Deadline <= now
                select attempt;

            return expiredAttemptsQuery
                .Include(attempt => attempt.AttemptQuestions)
                    .ThenInclude(question => question.AttemptQuestionOptions)
                .Include(attempt => attempt.AttemptAnswers)
                .ToListAsync(cancellationToken);
        }
    }
}