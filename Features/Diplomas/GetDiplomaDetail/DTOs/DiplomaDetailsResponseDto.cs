namespace exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;

public sealed class DiplomaDetailsResponseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}
