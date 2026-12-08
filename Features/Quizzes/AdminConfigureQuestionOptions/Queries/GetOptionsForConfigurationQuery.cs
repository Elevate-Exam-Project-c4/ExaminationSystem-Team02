using exam_system.Domain.Entities.Options;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries
{
    public sealed record GetOptionsForConfigurationQuery(
       List<Guid> OptionIds
   ) : IRequest<RequestResponse<List<OptionForConfigurationDto>>>;


    public sealed class GetOptionsForConfigurationQueryHandler
        : IRequestHandler<
            GetOptionsForConfigurationQuery,
            RequestResponse<List<OptionForConfigurationDto>>>
    {
        private readonly IGenericRepository<Option> _repository;

        public GetOptionsForConfigurationQueryHandler(
            IGenericRepository<Option> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<List<OptionForConfigurationDto>>> Handle(
            GetOptionsForConfigurationQuery request,
            CancellationToken cancellationToken)
        {
            var options = await _repository.GetAll()
                .AsNoTracking()
                .Where(o =>
                    request.OptionIds.Contains(o.Id) &&
                    !o.IsDeleted)
                .Select(o => new OptionForConfigurationDto
                {
                    Id = o.Id,
                    Text = o.Text
                })
                .ToListAsync(cancellationToken);

            return RequestResponse<List<OptionForConfigurationDto>>
                .Ok(options);
        }
    }

}
