using exam_system.Common.Enums.Quiz;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands;

public sealed class CreateQuizCommandHandler(
    IGenericRepository<Quiz> quizRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateQuizCommand, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(
        CreateQuizCommand request,
        CancellationToken cancellationToken)
    {
        var startUtc = request.StartDate.ToUniversalTime();
        var endUtc = request.EndDate.ToUniversalTime();
        var quiz = new Quiz
        {
            DiplomaId = request.DiplomaId,
            Title = request.Title.Trim(),
            Instructions = request.Instructions,
            StartDate = startUtc,
            EndDate = endUtc,
            DurationMinutes = request.DurationMinutes,
            PassScore = request.PassScore,
            MaxAttempts = request.MaxAttempts,
            Status = QuizStatus.Draft
        };

        await quizRepository.AddAsync(quiz, cancellationToken);
        if (await unitOfWork.CompleteAsync(cancellationToken) <= 0)
        {
            return RequestResponse<Guid>.Fail(
                Error.Failure("Quiz.CreateFailed", "Failed to create quiz."));
        }

        return RequestResponse<Guid>.Ok(quiz.Id);
    }
}
