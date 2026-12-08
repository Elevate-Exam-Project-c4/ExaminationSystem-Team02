using System.Text.Json.Serialization;

namespace exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;

public sealed record ReadinessCheckDto(
    string Code,
    bool Passed,
    string Message,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    Guid? QuestionId = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyList<Guid>? ChoiceIds = null);
