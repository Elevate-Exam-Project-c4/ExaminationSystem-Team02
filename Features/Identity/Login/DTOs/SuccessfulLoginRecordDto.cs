namespace exam_system.Features.Identity.Login.DTOs;

public sealed record SuccessfulLoginRecordDto(
    string AccessToken,
    DateTimeOffset AccessTokenExpirationDate,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpirationDate);