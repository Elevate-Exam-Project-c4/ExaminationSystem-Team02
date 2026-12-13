using exam_system.Common.Messaging;
using exam_system.Features.Identity.OTP.Commands;
using exam_system.Features.Identity.Student.Commands;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Identity.VerifyEmailOtp.Orchestrators;

public sealed record VerifyEmailOtpOrchestrator(string Email, string Otp)
    : ITransaction<RequestResponse>, ICommitOnFailure;

public sealed class VerifyEmailOtpOrchestratorHandler ( IMediator mediator )
    : ITransactionHandler<VerifyEmailOtpOrchestrator, RequestResponse>, ICommitOnFailure
{
    public async Task<RequestResponse> Handle(VerifyEmailOtpOrchestrator request, CancellationToken cancellationToken)
    {
        var checkValidOtpResult = await mediator.Send(new CheckValidOtpCodeCommand(
                        request.Email, 
                        request.Otp), cancellationToken);

        if (!checkValidOtpResult.Success)
            return checkValidOtpResult.Errors.ToArray();

        var data = checkValidOtpResult.Data;

        var changeAccountStatusResult = await mediator.Send(
            new ChangeStudentAccountStatusCommand(data.StudentEmail), cancellationToken);

        if (!changeAccountStatusResult.Success)
            return changeAccountStatusResult.Errors.ToArray();

        return RequestResponse.Ok();

    }
}