using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminQuizReadiness.Services;

public sealed class QuizReadinessSnapshotReader(AppDbContext dbContext)
{
    public async Task<QuizReadinessSnapshot?> LoadAsync(
        Guid quizId,
        CancellationToken cancellationToken = default)
    {
        var quiz = await dbContext.Quizzes
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(item => item.Id == quizId &&
            !item.IsDeleted &&
            !item.Diploma.IsDeleted)
            .Select(item => new
            {
                item.Id,
                item.StartDate,
                item.EndDate,
                item.DurationMinutes,
                item.PassScore,
                item.MaxAttempts
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (quiz is null)
        {
            return null;
        }

        var links = await dbContext.QuizQuestions
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(link => link.QuizId == quizId)
            .Select(link => new
            {
                link.QuestionId,
                link.OrderIndex,
                link.IsDeleted
            })
            .ToListAsync(cancellationToken);

        var questionIds = links
            .Select(link => link.QuestionId)
            .Distinct()
            .ToList();

        if (questionIds.Count == 0)
        {
            return new QuizReadinessSnapshot(
                quiz.Id,
                quiz.StartDate,
                quiz.EndDate,
                quiz.DurationMinutes,
                quiz.PassScore,
                quiz.MaxAttempts,
                []);
        }

        var questions = await dbContext.Questions
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(question => questionIds.Contains(question.Id))
            .Select(question => new
            {
                question.Id,
                question.IsDeleted,
                question.QuestionText
            })
            .ToListAsync(cancellationToken);

        var choices = await (
            from choiceLink in dbContext.QuestionOptions
                .AsNoTracking()
                .IgnoreQueryFilters()
            join option in dbContext.Options
                    .AsNoTracking()
                    .IgnoreQueryFilters()
                on choiceLink.OptionId equals option.Id into optionGroup
            from option in optionGroup.DefaultIfEmpty()
            where questionIds.Contains(choiceLink.QuestionId)
            select new
            {
                choiceLink.QuestionId,
                ChoiceId = choiceLink.OptionId,
                choiceLink.OrderIndex,
                choiceLink.IsDeleted,
                choiceLink.IsCorrect,
                ChoiceExists = option != null,
                ChoiceIsDeleted = option != null && option.IsDeleted,
                Text = option == null ? null : option.Text
            })
            .ToListAsync(cancellationToken);

        var questionsById = questions.ToDictionary(question => question.Id);
        var choicesByQuestionId = choices
            .GroupBy(choice => choice.QuestionId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<QuizReadinessChoiceSnapshot>)group
                    .Select(choice => new QuizReadinessChoiceSnapshot(
                        choice.ChoiceId,
                        choice.OrderIndex,
                        choice.IsDeleted,
                        choice.ChoiceExists,
                        choice.ChoiceIsDeleted,
                        choice.IsCorrect,
                        choice.Text))
                    .ToList());

        var assignedQuestions = links
            .Select(link =>
            {
                questionsById.TryGetValue(link.QuestionId, out var question);
                choicesByQuestionId.TryGetValue(link.QuestionId, out var questionChoices);

                return new QuizReadinessQuestionSnapshot(
                    link.QuestionId,
                    link.OrderIndex,
                    link.IsDeleted,
                    question is not null,
                    question?.IsDeleted ?? true,
                    question?.QuestionText,
                    questionChoices ?? Array.Empty<QuizReadinessChoiceSnapshot>());
            })
            .ToList();

        return new QuizReadinessSnapshot(
            quiz.Id,
            quiz.StartDate,
            quiz.EndDate,
            quiz.DurationMinutes,
            quiz.PassScore,
            quiz.MaxAttempts,
            assignedQuestions);
    }
}