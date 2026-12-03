using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public sealed class UpdateQuizCommandHandler
    : IRequestHandler<UpdateQuizCommand, RequestResponse<UpdatedQuizSettingsResponseDto>>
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

    public async Task<RequestResponse<UpdatedQuizSettingsResponseDto>> Handle(
        UpdateQuizCommand request,
        CancellationToken cancellationToken)
    {
        var quiz = await _quizRepo.GetByIdAsync(request.QuizId, cancellationToken);
        if (quiz is null || quiz.IsDeleted || quiz.DiplomaId != request.DiplomaId)
        {
            return RequestResponse<UpdatedQuizSettingsResponseDto>.Fail(
                Error.NotFound("Quiz.NotFound", "Quiz was not found in this diploma."));
        }

        var settings = request.UpdatedQuizSettingsRequestDto;
        var title = settings.Title.Trim();
        var titleExists = await TitleAlreadyExistsAsync(
            request.DiplomaId,
            request.QuizId,
            title,
            cancellationToken);

        if (titleExists)
        {
            return RequestResponse<UpdatedQuizSettingsResponseDto>.Fail(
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
            return RequestResponse<UpdatedQuizSettingsResponseDto>.Fail(
                Error.Failure(ErrorType.Failure.ToString(), "Failed to update quiz."));
        }

        return RequestResponse<UpdatedQuizSettingsResponseDto>.Ok(new(
            quiz.Id,
            quiz.DiplomaId,
            quiz.Title,
            quiz.Instructions,
            quiz.StartDate,
            quiz.EndDate,
            quiz.DurationMinutes,
            quiz.PassScore,
            quiz.MaxAttempts,
            quiz.Status.ToString()));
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
