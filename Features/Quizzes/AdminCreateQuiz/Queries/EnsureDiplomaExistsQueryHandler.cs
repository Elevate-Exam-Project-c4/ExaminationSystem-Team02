using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Queries;

public sealed class EnsureDiplomaExistsQueryHandler(
    IGenericRepository<Diploma> diplomaRepository)
    : IQueryHandler<EnsureDiplomaExistsQuery, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        EnsureDiplomaExistsQuery request,
        CancellationToken cancellationToken)
    {
        var exists = await diplomaRepository.GetAllAsync()
            .AnyAsync(d => d.Id == request.DiplomaId && !d.IsDeleted, cancellationToken);

        return exists
            ? RequestResponse.Ok()
            : RequestResponse.Fail(Error.NotFound("Diploma.NotFound", "Diploma was not found."));
    }
}
