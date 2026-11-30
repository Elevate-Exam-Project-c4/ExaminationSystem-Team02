namespace exam_system.Features.Shared.EndpointResponse;

public sealed record EndpointError(
    string Code,
    string Description,
    string Type,
    string? Field);

