namespace exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;

public sealed record PublishedQuizDto(
    Guid Id,
    string Title,
    string? Instructions,
    DateTime StartDate,
    DateTime EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts);
