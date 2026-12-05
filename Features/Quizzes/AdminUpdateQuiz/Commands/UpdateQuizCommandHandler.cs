using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public sealed class UpdateQuizCommandHandler(
    IGenericRepository<Quiz> quizRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateQuizCommand, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        UpdateQuizCommand request,
        CancellationToken cancellationToken)
    {
        var quiz = await quizRepository.GetByIdAsync(request.QuizId, cancellationToken);
        if (quiz is null || quiz.IsDeleted || quiz.DiplomaId != request.DiplomaId)
        {
            return RequestResponse<Guid>.Fail(
                Error.NotFound("Quiz.NotFound", "Quiz was not found in this diploma."));
        }

        var settings = request.Settings;
        quiz.Title = settings.Title.Trim();
        quiz.Instructions = settings.Instructions;
        quiz.StartDate = settings.StartDate;
        quiz.EndDate = settings.EndDate;
        quiz.DurationMinutes = settings.DurationMinutes;
        quiz.PassScore = settings.PassScore;
        quiz.MaxAttempts = settings.MaxAttempts;
        quiz.UpdatedAt = DateTime.UtcNow;

        if (await unitOfWork.CompleteAsync(cancellationToken) <= 0)
        {
            return RequestResponse<Guid>.Fail(
                Error.Failure("Quiz.UpdateFailed", "Failed to update quiz."));
        }

        return RequestResponse<Guid>.Ok(quiz.Id);
    }
}
