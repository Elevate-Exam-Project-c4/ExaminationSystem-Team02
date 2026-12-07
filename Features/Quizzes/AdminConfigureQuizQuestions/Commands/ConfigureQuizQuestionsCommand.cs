using exam_system.Domain.Entities.Questions;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands
{
    public sealed record ConfigureQuizQuestionsCommand(
       Guid QuizId,
       IReadOnlyDictionary<Guid, int> DesiredPositions
   ) : IRequest<RequestResponse>;

    public sealed class ConfigureQuizQuestionsCommandHandler : IRequestHandler<ConfigureQuizQuestionsCommand, RequestResponse>
    {
        private readonly IGenericRepository<QuizQuestion> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ConfigureQuizQuestionsCommandHandler(
            IGenericRepository<QuizQuestion> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse> Handle(ConfigureQuizQuestionsCommand request, CancellationToken cancellationToken)
        {
            var existingAssignments = await _repository
                .GetAllAsync()
                .IgnoreQueryFilters()
                .AsTracking()
                .Where(qq => qq.QuizId == request.QuizId)
                .ToDictionaryAsync(
                    qq => qq.QuestionId,
                    cancellationToken);

            var hasDeactivations = false;

            foreach (var assignment in existingAssignments.Values)
            {
                if (assignment.IsDeleted)
                    continue;

                var existsInRequest =
                    request.DesiredPositions.TryGetValue(
                        assignment.QuestionId,
                        out var desiredPosition);

                if (!existsInRequest ||
                    assignment.OrderIndex != desiredPosition)
                {
                    _repository.Delete(assignment);

                    hasDeactivations = true;
                }
            }

            if (hasDeactivations)
            {
                await _unitOfWork.CompleteAsync(cancellationToken);
            }

            var newAssignments = new List<QuizQuestion>();

            var hasChanges = false;

            foreach (var item in request.DesiredPositions)
            {
                if (existingAssignments.TryGetValue(item.Key,out var assignment))
                { 

                    if (!assignment.IsDeleted &&assignment.OrderIndex == item.Value)
                    {
                        continue;
                    }

                    assignment.IsDeleted = false;
                    assignment.DeletedAt = null;
                    assignment.OrderIndex = item.Value;

                    _repository.Update(assignment);

                    hasChanges = true;

                    continue;
                }

                newAssignments.Add(new QuizQuestion
                {
                    QuizId = request.QuizId,
                    QuestionId = item.Key,
                    OrderIndex = item.Value
                });
            }

            if (newAssignments.Count > 0)
            {
                await _repository.AddRangeAsync(
                    newAssignments,
                    cancellationToken);

                hasChanges = true;
            }

            if (hasChanges)
            {
                await _unitOfWork.CompleteAsync(cancellationToken);
            }

            return RequestResponse.Ok();
        }
    }
}
