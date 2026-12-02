namespace exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;

public sealed record ActiveAttemptDto(Guid AttemptId, Guid QuizId, DateTime Deadline);
