using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands
{
    public sealed class CreateQuizCommandHandler
        : IRequestHandler<CreateQuizCommand, RequestResponse<QuizSettingsResponseDto>>
    {
        private readonly IGenericRepository<Quiz> _quizRepo;
        private readonly IUnitOfWork _unitOfWork;

        public CreateQuizCommandHandler(
            IGenericRepository<Quiz> quizRepo,
            IUnitOfWork unitOfWork)
        {
            _quizRepo = quizRepo;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<QuizSettingsResponseDto>> Handle(CreateQuizCommand request, CancellationToken cancellationToken)
        {
            var settings = request.quizSettingsRequestDto;
            var title = settings.Title.Trim();

            var titleExists = await _quizRepo.GetAllAsync()
                .AnyAsync(q => q.DiplomaId == request.diplomaId
                    && q.Title.ToLower() == title.ToLower()
                    && !q.IsDeleted, cancellationToken);

            if (titleExists)
            {
                return RequestResponse<QuizSettingsResponseDto>.Fail(
                    Error.Conflict("Quiz.TitleAlreadyExists", "A quiz with this title already exists in this diploma.", "Title"));
            }

            var quiz = new Quiz
            {
                Id = Guid.NewGuid(),
                DiplomaId = request.diplomaId,
                Title = title,
                Instructions = settings.Instructions,
                StartDate = settings.StartDate,
                EndDate = settings.EndDate,
                DurationMinutes = settings.DurationMinutes,
                PassScore = settings.PassScore,
                MaxAttempts = settings.MaxAttempts,
                Status = QuizStatus.Draft
            };
            await _quizRepo.AddAsync(quiz, cancellationToken);
            if (await _unitOfWork.CompleteAsync(cancellationToken) <= 0)
            {
                return RequestResponse<QuizSettingsResponseDto>.Fail(
                    Error.Failure(ErrorType.Failure.ToString(), "Failed to create quiz."));
            }

            return RequestResponse<QuizSettingsResponseDto>.Ok(ToResponse(quiz));

        }

        internal static QuizSettingsResponseDto ToResponse(Quiz quiz) => new(
        quiz.Id, quiz.DiplomaId, quiz.Title, quiz.Instructions, quiz.StartDate, quiz.EndDate,
        quiz.DurationMinutes, quiz.PassScore, quiz.MaxAttempts, quiz.Status.ToString());
    }
}
