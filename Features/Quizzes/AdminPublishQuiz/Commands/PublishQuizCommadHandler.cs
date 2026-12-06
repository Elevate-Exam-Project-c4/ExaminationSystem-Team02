using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;
using exam_system.Features.Quizzes.AdminQuizReadiness.Services;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Commands;

public sealed class PublishQuizCommadHandler
    : IRequestHandler<PublishQuizCommand, RequestResponse<PublishQuizResultDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly QuizReadinessSnapshotReader _snapshotReader;
    private readonly QuizReadinessValidator _readinessValidator;

    public PublishQuizCommadHandler(
        IGenericRepository<Quiz> quizRepository,
        IUnitOfWork unitOfWork,
        QuizReadinessSnapshotReader snapshotReader,
        QuizReadinessValidator readinessValidator)
    {
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
        _snapshotReader = snapshotReader;
        _readinessValidator = readinessValidator;
    }

    public async Task<RequestResponse<PublishQuizResultDto>> Handle(
        PublishQuizCommand request,
        CancellationToken cancellationToken)
    {
        var quiz = await _quizRepository.GetAll()
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                item => item.Id == request.quizId && !item.IsDeleted,
                cancellationToken);

        if (quiz is null)
        {
            return RequestResponse<PublishQuizResultDto>.Fail(
                Error.NotFound("Quiz.NotFound", "Quiz not found."));
        }

        var snapshot = await _snapshotReader.LoadAsync(
            quiz.Id,
            cancellationToken);

        if (snapshot is null)
        {
            return RequestResponse<PublishQuizResultDto>.Fail(
                Error.NotFound("Quiz.NotFound", "Quiz not found."));
        }

        var readiness = _readinessValidator.Validate(snapshot);
        if (!readiness.IsReady)
        {
            return RequestResponse<PublishQuizResultDto>.Fail(
                Error.Conflict(
                    "Quiz.NotReady",
                    "Resolve the failed readiness checks before publishing."));
        }

        if (quiz.Status != QuizStatus.Published)
        {
            quiz.Status = QuizStatus.Published;
            quiz.PublishedAt = DateTime.UtcNow;
            _quizRepository.Update(quiz);

            if (await _unitOfWork.CompleteAsync(cancellationToken) <= 0)
            {
                return RequestResponse<PublishQuizResultDto>.Fail(
                    Error.Failure("Quiz.PublishFailed", "Failed to publish quiz."));
            }
        }

        return RequestResponse<PublishQuizResultDto>.Ok(
            new PublishQuizResultDto(quiz.Id, true, readiness));
    }
}
