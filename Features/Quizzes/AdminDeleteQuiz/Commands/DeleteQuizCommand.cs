
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Commands
{
    public sealed record DeleteQuizCommand(Guid QuizId)
     : ICommand<RequestResponse>;


    public sealed class DeleteQuizCommandHandler
     : ICommandHandler<DeleteQuizCommand, RequestResponse>
    {
        private readonly IGenericRepository<Quiz> _repository;

        public DeleteQuizCommandHandler(
            IGenericRepository<Quiz> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse> Handle(
            DeleteQuizCommand request,
            CancellationToken cancellationToken)
        {
            var quiz = await _repository.GetAll()
            .AsTracking()
            .FirstOrDefaultAsync(
            q => q.Id == request.QuizId && !q.IsDeleted,
            cancellationToken);
            if (quiz is null)
            {
                return RequestResponse.Fail(
                    Error.NotFound(
                        "Quiz.NotFound",
                        "Quiz was not found."));
            }

            _repository.Delete(quiz);

            return RequestResponse.Ok();
        }
    }
}
