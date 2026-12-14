using exam_system.Common.Messaging;
using exam_system.Features.Identity.OTP.Commands;
using exam_system.Features.Identity.OTP.Errors;
using exam_system.Features.Identity.Student.Commands;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Identity.VerifyEmailOtp.Orchestrators;

public sealed record VerifyEmailOtpOrchestrator(string Email, string Otp)
    : ISerializableTransaction<RequestResponse>, ICommitOnFailure
{
    public bool ShouldCommitOnFailure(RequestResponse response)
        => response.Errors.Any(error =>
            error.Code == OtpErrors.InvalidOtp.Code ||
            error.Code == OtpErrors.Expired.Code);
}

public sealed class VerifyEmailOtpOrchestratorHandler ( IMediator mediator )
    : ITransactionHandler<VerifyEmailOtpOrchestrator, RequestResponse>
{
    public async Task<RequestResponse> Handle(VerifyEmailOtpOrchestrator request, CancellationToken cancellationToken)
    {
        var checkValidOtpResult = await mediator.Send(new CheckValidOtpCodeCommand(
                        request.Email, 
                        request.Otp), cancellationToken);

        if (!checkValidOtpResult.Success)
            return checkValidOtpResult.Errors.ToArray();

        var changeAccountStatusResult = await mediator.Send(
            new ChangeStudentAccountStatusCommand(request.Email), cancellationToken);

        if (!changeAccountStatusResult.Success)
            return changeAccountStatusResult.Errors.ToArray();

        return RequestResponse.Ok();

    }
}