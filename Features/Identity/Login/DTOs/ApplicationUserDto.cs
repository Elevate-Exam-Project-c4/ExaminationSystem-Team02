using exam_system.Common.Enums.User;

namespace exam_system.Features.Identity.Login.DTOs;

public sealed record ApplicationUserDto(
    Guid Id, 
    string Email,
    string FullName,
    UserTypes Role);