namespace exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;

/// <param name="Used">All non-deleted attempts of the student on the quiz.</param>
/// <param name="BestScore">Best FINALIZED score (submitted or timed out); null if none.</param>
public sealed record StudentQuizAttemptStatsDto(Guid QuizId, int Used, decimal? BestScore);
