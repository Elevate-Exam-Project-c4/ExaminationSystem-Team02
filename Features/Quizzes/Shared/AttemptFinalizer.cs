using exam_system.Common.Enums.Attempt;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.Shared
{
    public sealed class AttemptFinalizer(IGenericRepository<QuizAttempt> attemptRepo)
        : IAttemptFinalizer
    {
        public Task<QuizAttempt?> LoadForFinalizationAsync(
            Guid attemptId,
            CancellationToken cancellationToken)
        {
            return attemptRepo.GetAll()
                .IgnoreQueryFilters()
                .AsTracking()
                .AsSplitQuery()
                .Include(attempt => attempt.AttemptQuestions)
                    .ThenInclude(question => question.AttemptQuestionOptions)
                .Include(attempt => attempt.AttemptAnswers)
                .Where(attempt => attempt.Id == attemptId && !attempt.IsDeleted)
                .SingleOrDefaultAsync(cancellationToken);
        }

        public void FinalizeAsTimedOut(QuizAttempt attempt, DateTime now)
        {
            var answersByQuestion = attempt.AttemptAnswers
                .Where(answer => !answer.IsDeleted)
                .ToDictionary(answer => answer.QuestionId);

            var correctCount = 0;
            foreach (var question in attempt.AttemptQuestions)
            {
                var correctOptionId = question.AttemptQuestionOptions
                    .Where(option => option.IsCorrect)
                    .Select(option => (Guid?)option.OptionId)
                    .SingleOrDefault();

                answersByQuestion.TryGetValue(question.QuestionId, out var answer);
                var isCorrect = answer?.SelectedOptionId is Guid selectedOptionId
                    && correctOptionId == selectedOptionId;

                if (answer is not null)
                    answer.IsCorrect = isCorrect;

                if (isCorrect)
                    correctCount++;
            }

            var score = attempt.AttemptQuestions.Count == 0
                ? 0m
                : decimal.Round(
                    correctCount * 100m / attempt.AttemptQuestions.Count,
                    2,
                    MidpointRounding.AwayFromZero);

            attempt.Status = AttemptStatus.TimedOut;
            attempt.SubmittedAt = now;
            attempt.Score = score;
            attempt.Passed = score >= attempt.PassScoreSnapshot;
            attempt.NavigationVersion++;
        }
    }
}
