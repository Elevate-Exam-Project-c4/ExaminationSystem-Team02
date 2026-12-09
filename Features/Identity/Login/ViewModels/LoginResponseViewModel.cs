namespace exam_system.Features.Identity.Login.ViewModels;

public sealed record LoginResponseViewModel(
    Guid Id,
    string Email,
    string FullName,
    string Role,
    string AccessToken,
    DateTimeOffset ExpiresAt);
