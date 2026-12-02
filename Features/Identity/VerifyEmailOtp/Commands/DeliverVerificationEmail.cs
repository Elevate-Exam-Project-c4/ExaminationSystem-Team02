using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Features.Identity.VerifyEmailOtp.Errors;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Identity.VerifyEmailOtp.Commands;

public sealed record DeliverVerificationEmail(string Email, string Otp)
    : ICommand<RequestResponse>;

public sealed class DeliverVerificationCodeHandler(
    IEmailOtpVerificationService emailOtpVerificationService)
    : ICommandHandler<DeliverVerificationEmail, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        DeliverVerificationEmail request,
        CancellationToken cancellationToken)
    {
        try
        {
            await emailOtpVerificationService.SendOtpAsync(
                request.Email,
                request.Otp,
                cancellationToken);

            return RequestResponse.Ok();
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            // Log the exception.
            return VerificationEmailErrors.FailedToSendVerificationEmail;
        }
    }
}
