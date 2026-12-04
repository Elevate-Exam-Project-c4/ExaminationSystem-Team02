using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public sealed class UpdateQuizCommandHandler
    : IRequestHandler<UpdateQuizCommand, RequestResponse<Guid>>
{
    private readonly IGenericRepository<Quiz> _quizRepo;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateQuizCommandHandler(
        IGenericRepository<Quiz> quizRepo,
        IUnitOfWork unitOfWork)
    {
        _quizRepo = quizRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<Guid>> Handle(
        UpdateQuizCommand request,
        CancellationToken cancellationToken)
    {
        var quiz = await _quizRepo.GetByIdAsync(request.QuizId, cancellationToken);
        if (quiz is null || quiz.IsDeleted || quiz.DiplomaId != request.DiplomaId)
        {
            return RequestResponse<Guid>.Fail(
                Error.NotFound("Quiz.NotFound", "Quiz was not found in this diploma."));
        }

        var settings = request.UpdatedQuizSettingsRequestDto;
        var hasAttempts = await _quizRepo.GetAllAsync()
            .IgnoreQueryFilters()
            .Where(q => q.Id == quiz.Id)
            .AnyAsync(q => q.QuizAttempts.Any(), cancellationToken);

        var lockedSettingsChanged =
            quiz.StartDate != settings.StartDate ||
            quiz.EndDate != settings.EndDate ||
            quiz.DurationMinutes != settings.DurationMinutes ||
            quiz.PassScore != settings.PassScore ||
            quiz.MaxAttempts != settings.MaxAttempts;

        if (hasAttempts && lockedSettingsChanged)
        {
            return RequestResponse<Guid>.Fail(
                Error.Conflict(
                    "Quiz.SettingsLocked",
                    "Quiz assessment settings cannot be modified after the first attempt."));
        }

        var title = settings.Title.Trim();
        var titleExists = await TitleAlreadyExistsAsync(
            request.DiplomaId,
            request.QuizId,
            title,
            cancellationToken);

        if (titleExists)
        {
            return RequestResponse<Guid>.Fail(
                Error.Conflict("Quiz.TitleAlreadyExists", "A quiz with this title already exists in this diploma.", "Title"));
        }

        quiz.Title = title;
        quiz.Instructions = settings.Instructions;
        quiz.StartDate = settings.StartDate;
        quiz.EndDate = settings.EndDate;
        quiz.DurationMinutes = settings.DurationMinutes;
        quiz.PassScore = settings.PassScore;
        quiz.MaxAttempts = settings.MaxAttempts;
        quiz.UpdatedAt = DateTime.UtcNow;

        if (await _unitOfWork.CompleteAsync(cancellationToken) <= 0)
        {
            return RequestResponse<Guid>.Fail(
                Error.Failure(ErrorType.Failure.ToString(), "Failed to update quiz."));
        }

        return RequestResponse<Guid>.Ok(quiz.Id);
    }

    private async Task<bool> TitleAlreadyExistsAsync(
        Guid diplomaId,
        Guid quizId,
        string title,
        CancellationToken cancellationToken)
    {
        return await _quizRepo.GetAllAsync()
            .AnyAsync(q => q.DiplomaId == diplomaId
                && q.Id != quizId
                && q.Title.ToLower() == title.ToLower()
                && !q.IsDeleted, cancellationToken);
    }
}
