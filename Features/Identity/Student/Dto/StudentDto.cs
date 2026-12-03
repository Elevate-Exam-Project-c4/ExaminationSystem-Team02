namespace exam_system.Features.Identity.Student.Dto;

public sealed record StudentDto(
    Guid Id,
    string FullName, 
    string Email);