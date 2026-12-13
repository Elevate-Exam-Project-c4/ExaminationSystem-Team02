using exam_system.Features.Identity.OTP.Queries;
using exam_system.Features.Identity.Student.Errors;
using exam_system.Features.Identity.Student.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Identity.VerifyEmailOtp.Orchestrators;

public sealed record VerifyEmailOtpOrchestrator(string Email, string Otp)
    : IRequest<RequestResponse>;

public sealed class VerifyEmailOtpOrchestratorHandler ( IMediator mediator )
    : IRequestHandler<VerifyEmailOtpOrchestrator, RequestResponse>
{
    public async Task<RequestResponse> Handle(VerifyEmailOtpOrchestrator request, CancellationToken cancellationToken)
    {
        var isEmailExistResult = await mediator.Send(new IsEmailExistQuery(request.Email), cancellationToken);
        if (!isEmailExistResult.Data)
            return StudentErrors.StudentNotFound;

        var getstudentIdResult = await mediator.Send(new GetStudentIdByEmail(request.Email), cancellationToken);
        if (!getstudentIdResult.Success)
            return Error.Failure("Student.Query", "Some thing went wrong!");

        var studentId = getstudentIdResult.Data;

        var checkValidOtpResult = await mediator.Send(new CheckValidOtpCodeQuery(
                        studentId, 
                        request.Email, 
                        request.Otp), cancellationToken);




    }
}