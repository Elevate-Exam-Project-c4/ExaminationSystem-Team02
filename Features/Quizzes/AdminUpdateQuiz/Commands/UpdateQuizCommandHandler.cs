using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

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
        var quiz = await quizRepository.GetAll()
            .AsTracking()
            .FirstOrDefaultAsync(q => q.Id == request.QuizId
                && q.DiplomaId == request.DiplomaId
                && !q.IsDeleted
                && !q.Diploma.IsDeleted,
                cancellationToken);

        if (quiz is null)
        {
            return RequestResponse<Guid>.Fail(
                Error.NotFound("Quiz.NotFound", "Quiz was not found in this diploma."));
        }

        var startUtc = request.StartDate.ToUniversalTime();
        var endUtc = request.EndDate.ToUniversalTime();
        quiz.Title = request.Title.Trim();
        quiz.Instructions = request.Instructions;
        quiz.StartDate = startUtc;
        quiz.EndDate = endUtc;
        quiz.DurationMinutes = request.DurationMinutes;
        quiz.PassScore = request.PassScore;
        quiz.MaxAttempts = request.MaxAttempts;
        quiz.UpdatedAt = DateTime.UtcNow;

        if (await unitOfWork.CompleteAsync(cancellationToken) <= 0)
        {
            return RequestResponse<Guid>.Fail(
                Error.Failure("Quiz.UpdateFailed", "Failed to update quiz."));
        }

        return RequestResponse<Guid>.Ok(quiz.Id);
    }
}
