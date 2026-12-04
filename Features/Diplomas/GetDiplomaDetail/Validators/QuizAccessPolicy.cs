using exam_system.Common.Enums.Quiz;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Validators
{
    public static class QuizAccessPolicy
    {
        /// <summary>
        /// Upcoming  : now &lt; StartDate
        /// Available : StartDate &lt;= now &lt; EndDate
        /// EntryClosed : now &gt;= EndDate and unexpired in-progress attempts remain
        /// Finished  : now &gt;= EndDate and no unexpired in-progress attempts remain
        /// Callers must finalize expired attempts first and pass only UNEXPIRED active attempts.
        /// </summary>
        public static QuizAvailability DeriveAvailability(
            DateTime startDate,
            DateTime endDate,
            DateTime now,
            bool hasActiveAttempts)
        {
            if (now < startDate)
                return QuizAvailability.Upcoming;

            if (now < endDate)
                return QuizAvailability.Available;

            return hasActiveAttempts
                ? QuizAvailability.EntryClosed
                : QuizAvailability.Finished;
        }

        /// <summary>Null MaxAttempts means unlimited, so remaining is null as well.</summary>
        public static int? RemainingAttempts(int? maxAttempts, int attemptsUsed)
            => maxAttempts is null
                ? null
                : Math.Max(0, maxAttempts.Value - attemptsUsed);

        /// <summary>
        /// Resume wins over everything (it is allowed after EndDate and without re-checking enrollment).
        /// Otherwise the FIRST failing rule is reported, in the order:
        /// window (not open / closed) -> enrollment -> attempts exhausted -> another active attempt.
        /// A passing score never blocks a retake.
        /// </summary>
        public static QuizAccess Evaluate(
            QuizAvailability availability,
            bool isEnrolled,
            int? remainingAttempts,
            bool hasActiveAttemptOnThisQuiz,
            bool hasActiveAttemptOnAnotherQuiz)
        {
            if (hasActiveAttemptOnThisQuiz)
                return new QuizAccess(false, true, StartBlockedReason.AttemptInProgress);

            var reason = availability switch
            {
                QuizAvailability.Upcoming => StartBlockedReason.NotOpenYet,
                QuizAvailability.EntryClosed or QuizAvailability.Finished => StartBlockedReason.Closed,
                _ => StartBlockedReason.None
            };

            if (reason == StartBlockedReason.None && !isEnrolled)
                reason = StartBlockedReason.NotEnrolled;

            if (reason == StartBlockedReason.None && remainingAttempts is 0)
                reason = StartBlockedReason.AttemptsExhausted;

            if (reason == StartBlockedReason.None && hasActiveAttemptOnAnotherQuiz)
                reason = StartBlockedReason.AnotherAttemptActive;

            return new QuizAccess(reason == StartBlockedReason.None, false, reason);
        }
    }

    public readonly record struct QuizAccess(
        bool CanStart,
        bool CanResume,
        StartBlockedReason BlockedReason);

}
