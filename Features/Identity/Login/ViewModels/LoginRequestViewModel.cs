namespace exam_system.Features.Identity.Login.ViewModels;

public sealed record LoginRequestViewModel(
    string Email,
    string Password);