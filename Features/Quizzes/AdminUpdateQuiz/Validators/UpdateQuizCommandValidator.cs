using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;
using exam_system.Persistence.DataAccess;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Validators;

public sealed class UpdateQuizCommandValidator : AbstractValidator<UpdateQuizCommand>
{
    public UpdateQuizCommandValidator(IGenericRepository<Quiz> quizRepository)
    {
        RuleFor(x => x.UpdatedQuizSettingsRequestDto)
            .SetValidator(new UpdatedQuizSettingsRequestDtoValidator());

        RuleFor(x => x.DiplomaId)
            .NotEmpty()
            .WithErrorCode("Diploma.InvalidId")
            .WithMessage("Diploma ID is required.");

        RuleFor(x => x.QuizId)
            .NotEmpty()
            .WithErrorCode("Quiz.InvalidId")
            .WithMessage("Quiz ID is required.")
            .MustAsync(async (command, quizId, cancellationToken) =>
                await quizRepository.GetAllAsync()
                    .AnyAsync(q => q.Id == quizId
                        && q.DiplomaId == command.DiplomaId
                        && !q.IsDeleted, cancellationToken))
            .WithErrorCode("Quiz.NotFound")
            .WithMessage("Quiz was not found in this diploma.");

        RuleFor(x => x.UpdatedQuizSettingsRequestDto.Title)
            .MustAsync(async (command, title, cancellationToken) =>
                !await quizRepository.GetAllAsync()
                    .AnyAsync(q => q.DiplomaId == command.DiplomaId
                        && q.Id != command.QuizId
                        && q.Title.ToLower() == title.Trim().ToLower()
                        && !q.IsDeleted, cancellationToken))
            .WithErrorCode("Quiz.TitleAlreadyExists")
            .WithMessage("A quiz with this title already exists in this diploma.")
            .When(x => !string.IsNullOrWhiteSpace(x.UpdatedQuizSettingsRequestDto.Title));
    }
}
