using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Persistence.DataAccess;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Validators;

public sealed class CreateQuizCommandValidator : AbstractValidator<CreateQuizCommand>
{
    public CreateQuizCommandValidator(
        IGenericRepository<Diploma> diplomaRepository,
        IGenericRepository<Quiz> quizRepository)
    {
        RuleFor(x => x.quizSettingsRequestDto)
            .SetValidator(new QuizSettingsRequestDtoValidator());

        RuleFor(x => x.diplomaId)
            .NotEmpty()
            .WithErrorCode("Diploma.InvalidId")
            .WithMessage("Diploma ID is required.")
            .MustAsync(async (diplomaId, cancellationToken) =>
                await diplomaRepository.GetAllAsync()
                    .AnyAsync(d => d.Id == diplomaId, cancellationToken))
            .WithErrorCode("Diploma.NotFound")
            .WithMessage("Diploma not found.");

        RuleFor(x => x.quizSettingsRequestDto.Title)
            .MustAsync(async (request, title, cancellationToken) =>
                !await quizRepository.GetAllAsync()
                    .AnyAsync(q => q.DiplomaId == request.diplomaId
                        && q.Title.ToLower() == title.Trim().ToLower()
                        && !q.IsDeleted,
                        cancellationToken))
            .WithErrorCode("Quiz.TitleAlreadyExists")
            .WithMessage("A quiz with this title already exists in this diploma.")
            .When(x => !string.IsNullOrWhiteSpace(x.quizSettingsRequestDto.Title));

    }
}
