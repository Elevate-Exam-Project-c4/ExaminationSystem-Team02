using exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;

namespace exam_system.Features.Quizzes.AdminQuizReadiness.Services;

public sealed class QuizReadinessValidator
{
    public ReadinessResultDto Validate(
        QuizReadinessSnapshot snapshot,
        DateTimeOffset? checkedAt = null)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var checks = new List<ReadinessCheckDto>();

        // Detached (soft-deleted) links are history only and must never affect readiness.
        var currentLinks = snapshot.Questions
            .Where(question => !question.LinkIsDeleted)
            .ToList();

        var activeQuestions = currentLinks
            .Where(question => question.QuestionExists && !question.QuestionIsDeleted)
            .ToList();

        AddCheck(
            checks,
            "Quiz.HasActiveQuestion",
            activeQuestions.Count > 0,
            "Quiz must have at least one active assigned question.");

        AddCheck(
            checks,
            "Quiz.DurationPositive",
            snapshot.DurationMinutes > 0,
            "Quiz duration must be greater than zero.");

        AddCheck(
            checks,
            "Quiz.PassScoreInRange",
            snapshot.PassScore is >= 0 and <= 100,
            "Quiz pass score must be between 0 and 100.");

        AddCheck(
            checks,
            "Quiz.MaxAttemptsPositive",
            snapshot.MaxAttempts is null or > 0,
            "Maximum attempts must be positive or unlimited.");

        AddCheck(
            checks,
            "Quiz.StartDatePresent",
            snapshot.StartDate.HasValue,
            "Quiz start date is required.");

        AddCheck(
            checks,
            "Quiz.EndDatePresent",
            snapshot.EndDate.HasValue,
            "Quiz end date is required.");

        AddCheck(
            checks,
            "Quiz.DateRangeValid",
            snapshot.StartDate.HasValue
                && snapshot.EndDate.HasValue
                && snapshot.EndDate.Value > snapshot.StartDate.Value,
            "Quiz end date must be later than its start date.");

        var duplicateQuestionIds = currentLinks
            .GroupBy(question => question.QuestionId)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();

        AddCheck(
            checks,
            "Quiz.QuestionIdsUnique",
            duplicateQuestionIds.Length == 0,
            "Assigned question IDs must be distinct.");

        var duplicatePositions = currentLinks
            .GroupBy(question => question.OrderIndex)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();

        AddCheck(
            checks,
            "Quiz.QuestionPositionsUnique",
            duplicatePositions.Length == 0,
            duplicatePositions.Length == 0
                ? "Assigned question positions are unique."
                : $"Assigned question positions must be unique. Duplicate positions: {string.Join(", ", duplicatePositions)}.");

        foreach (var question in currentLinks)
        {
            ValidateQuestion(question, checks);
        }

        return new ReadinessResultDto(
            snapshot.QuizId,
            checks.All(check => check.Passed),
            checkedAt ?? DateTimeOffset.UtcNow,
            checks);
    }

    private static void ValidateQuestion(
        QuizReadinessQuestionSnapshot question,
        ICollection<ReadinessCheckDto> checks)
    {
        AddCheck(
            checks,
            "QuizQuestion.QuestionActive",
            question.QuestionExists && !question.QuestionIsDeleted,
            "Assigned question must exist and must not be deleted.",
            question.QuestionId);

        var questionTextValid = !string.IsNullOrWhiteSpace(question.QuestionText)
            && question.QuestionText.Trim().Length <= 2000;

        AddCheck(
            checks,
            "QuizQuestion.QuestionTextValid",
            questionTextValid,
            "Question text must contain between 1 and 2000 characters.",
            question.QuestionId);

        AddCheck(
            checks,
            "QuizQuestion.PositionNonNegative",
            question.OrderIndex >= 0,
            "Question position cannot be negative.",
            question.QuestionId);

        // Only current (non-detached) option links count; detached ones are history.
        var currentChoices = question.Choices
            .Where(choice => !choice.LinkIsDeleted)
            .ToList();

        var invalidTargetChoiceIds = currentChoices
            .Where(choice => !choice.ChoiceExists || choice.ChoiceIsDeleted)
            .Select(choice => choice.ChoiceId)
            .ToArray();

        AddCheck(
            checks,
            "Question.ChoiceTargetsActive",
            invalidTargetChoiceIds.Length == 0,
            "All assigned choices must exist and be active.",
            question.QuestionId,
            invalidTargetChoiceIds);

        AddCheck(
            checks,
            "Question.MinimumActiveChoices",
            currentChoices.Count >= 2,
            "Question must have at least two assigned choices.",
            question.QuestionId);

        AddCheck(
            checks,
            "Question.ChoicePositionsNonNegative",
            currentChoices.All(choice => choice.OrderIndex >= 0),
            "Choice positions cannot be negative.",
            question.QuestionId,
            currentChoices
                .Where(choice => choice.OrderIndex < 0)
                .Select(choice => choice.ChoiceId)
                .ToArray());

        var duplicatePositionChoiceIds = currentChoices
            .GroupBy(choice => choice.OrderIndex)
            .Where(group => group.Count() > 1)
            .SelectMany(group => group.Select(choice => choice.ChoiceId))
            .ToArray();

        AddCheck(
            checks,
            "Question.ChoicePositionsUnique",
            duplicatePositionChoiceIds.Length == 0,
            "Choice positions must be unique.",
            question.QuestionId,
            duplicatePositionChoiceIds);

        var duplicateChoiceIds = currentChoices
            .GroupBy(choice => choice.ChoiceId)
            .Where(group => group.Count() > 1)
            .SelectMany(group => group.Select(choice => choice.ChoiceId))
            .Distinct()
            .ToArray();

        AddCheck(
            checks,
            "Question.ChoiceIdsUnique",
            duplicateChoiceIds.Length == 0,
            "Active choice IDs must be distinct.",
            question.QuestionId,
            duplicateChoiceIds);

        var blankChoiceIds = currentChoices
            .Where(choice => string.IsNullOrWhiteSpace(choice.Text))
            .Select(choice => choice.ChoiceId)
            .ToArray();

        AddCheck(
            checks,
            "Question.ChoiceTextPresent",
            blankChoiceIds.Length == 0,
            "Active choices must have nonblank text.",
            question.QuestionId,
            blankChoiceIds);

        var duplicateChoiceTextIds = currentChoices
            .Where(choice => !string.IsNullOrWhiteSpace(choice.Text))
            .GroupBy(choice => choice.Text!.Trim(), StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .SelectMany(group => group.Select(choice => choice.ChoiceId))
            .Distinct()
            .ToArray();

        AddCheck(
            checks,
            "Question.ChoiceTextUnique",
            duplicateChoiceTextIds.Length == 0,
            "Active choice text must be unique after trimming and ignoring case.",
            question.QuestionId,
            duplicateChoiceTextIds);

        var correctChoiceCount = currentChoices.Count(choice => choice.IsCorrect);
        var correctChoiceIds = currentChoices
            .Where(choice => choice.IsCorrect)
            .Select(choice => choice.ChoiceId)
            .ToArray();

        AddCheck(
            checks,
            "Question.ExactlyOneCorrectChoice",
            correctChoiceCount == 1,
            "Question must have exactly one active correct choice.",
            question.QuestionId,
            correctChoiceCount == 1 ? null : correctChoiceIds);
    }

    private static void AddCheck(
        ICollection<ReadinessCheckDto> checks,
        string code,
        bool passed,
        string message,
        Guid? questionId = null,
        IReadOnlyList<Guid>? choiceIds = null)
    {
        checks.Add(new ReadinessCheckDto(
            code,
            passed,
            message,
            questionId,
            choiceIds is { Count: > 0 } ? choiceIds : null));
    }
}