namespace exam_system.Common.Enums.Quiz;

/// <summary>
/// Why a student cannot start a NEW attempt on a quiz. <see cref="None"/> means starting is allowed.
/// </summary>
public enum StartBlockedReason : byte
{
    None = 0,
    NotOpenYet = 1,
    Closed = 2,
    NotEnrolled = 3,
    AttemptsExhausted = 4,
    AnotherAttemptActive = 5,

    /// <summary>The student already has an unexpired attempt on THIS quiz: resume it instead.</summary>
    AttemptInProgress = 6
}
