namespace exam_system.Features.Shared.RequestResponseResult;

public sealed record Error(
    string Code,
    string Description,
    ErrorType Type,
    string? Field = null,
    object? Details = null)
{
    public static Error Validation(string code, string description, string? field = null)
        => new(code, description, ErrorType.Validation, field);
    public static Error Failure(string code, string description)
        => new(code, description, ErrorType.Failure);

    public static Error NotFound(string code, string description)
        => new(code, description, ErrorType.NotFound);

    public static Error Conflict(string code, string description, string? field = null, object? details = null)
        => new(code, description, ErrorType.Conflict, field, details);

    public static Error Unauthorized(string code, string description)
        => new(code, description, ErrorType.Unauthorized);

    public static Error Forbidden(string code, string description)
        => new(code, description, ErrorType.Forbidden);

    public static Error Unexpected(string code, string description)
        => new(code, description, ErrorType.Failure);
}