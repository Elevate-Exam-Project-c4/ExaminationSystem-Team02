using exam_system.Common.Enums.User;
using System.Runtime.CompilerServices;

namespace exam_system.Features.Identity.Login.DTOs;

public sealed record LoginResponseDto(
    Guid Id,
    string Email,
    string FullName,
    UserTypes Role,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);  