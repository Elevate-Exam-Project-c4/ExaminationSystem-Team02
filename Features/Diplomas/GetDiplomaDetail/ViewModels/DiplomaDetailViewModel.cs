using exam_system.Common.Enums.Quiz;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.ViewModels;

public sealed record DiplomaDetailViewModel(
    Guid Id,
    string Title,
    string? Description,
    bool IsEnrolled,
    IReadOnlyList<DiplomaQuizViewModel> Quizzes);

public sealed record DiplomaQuizViewModel(
    Guid Id,
    string Title,
    string? Instructions,
    int QuestionCount,
    DateTime StartDate,
    DateTime EndDate,
    int DurationMinutes,
    decimal PassScore,
    decimal? BestScore,
    int? MaxAttempts,
    int AttemptsUsed,
    int? RemainingAttempts,
    string Availability,
    QuizAccessViewModel Access);

/// <param name="BlockedReason">Null when CanStart is true; otherwise why a NEW attempt cannot start.</param>
public sealed record QuizAccessViewModel(
    bool CanStart,
    bool CanResume,
    Guid? ActiveAttemptId,
    DateTime? ActiveAttemptDeadline,
    string? BlockedReason,
    string? BlockedMessage);

public static class DiplomaDetailViewModelMapper
{
    public static DiplomaDetailViewModel ToViewModel(DiplomaDetailDto dto)
        => new(
            dto.Id,
            dto.Title,
            dto.Description,
            dto.IsEnrolled,
            dto.Quizzes.Select(ToQuizViewModel).ToList());

    private static DiplomaQuizViewModel ToQuizViewModel(DiplomaDetailQuizDto q)
        => new(
            q.Id,
            q.Title,
            q.Instructions,
            q.QuestionCount,
            q.StartDate,
            q.EndDate,
            q.DurationMinutes,
            q.PassScore,
            q.BestScore,
            q.MaxAttempts,
            q.AttemptsUsed,
            q.RemainingAttempts,
            q.Availability.ToString(),
            new QuizAccessViewModel(
                q.CanStart,
                q.CanResume,
                q.ActiveAttemptId,
                q.ActiveAttemptDeadline,
                q.StartBlockedReason == StartBlockedReason.None ? null : q.StartBlockedReason.ToString(),
                MessageFor(q)));

    private static string? MessageFor(DiplomaDetailQuizDto q) => q.StartBlockedReason switch
    {
        StartBlockedReason.None => null,
        StartBlockedReason.NotOpenYet => $"This quiz opens on {q.StartDate:yyyy-MM-dd HH:mm} UTC.",
        StartBlockedReason.Closed => "This quiz is closed.",
        StartBlockedReason.NotEnrolled => "Enroll in this diploma to start its quizzes.",
        StartBlockedReason.AttemptsExhausted => "You have used all of your attempts for this quiz.",
        StartBlockedReason.AnotherAttemptActive => "Finish your in-progress attempt on another quiz before starting a new one.",
        StartBlockedReason.AttemptInProgress => "You have an attempt in progress for this quiz. Resume it.",
        _ => null
    };
}
