using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Features.Quizzes.Shared
{
    public interface IAttemptFinalizer
    {
        Task<QuizAttempt?> LoadForFinalizationAsync(Guid attemptId, CancellationToken cancellationToken);

        void FinalizeAsTimedOut(QuizAttempt attempt, DateTime now);
    }
}
