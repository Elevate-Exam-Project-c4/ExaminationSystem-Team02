using exam_system.Common.Messaging;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Diplomas.EnrollDiploma.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Diplomas.EnrollDiploma.Orchestrators;

public record EnrollInDiplomaOrchestrator(Guid StudentId, Guid DiplomaId)
    : ISerializableTransaction<RequestResponse>;

public class EnrollInDiplomaOrchestratorHandler(ISender sender)
    : IRequestHandler<EnrollInDiplomaOrchestrator, RequestResponse>
{
    public async Task<RequestResponse> Handle(EnrollInDiplomaOrchestrator request, CancellationToken cancellationToken)
    {
        var eligibility = await sender.Send(new GetEnrollmentEligibilityQuery(request.StudentId, request.DiplomaId), cancellationToken);
        if (!eligibility.Success)
            return RequestResponse.Fail(eligibility.Errors.ToArray());

        // TransactionBehavior owns the serializable transaction and commits after the successful write.
        return await sender.Send(new EnrollInDiplomaCommand(request.StudentId, request.DiplomaId), cancellationToken);
    }
}