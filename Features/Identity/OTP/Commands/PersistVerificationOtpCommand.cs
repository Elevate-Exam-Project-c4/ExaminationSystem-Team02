using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;

namespace exam_system.Features.Identity.OTP.Commands;

public sealed record PersistVerificationOtpCommand(string Email, string PlainOtp)
    : ICommand<RequestResponse>;


public sealed class PersistVerificationOtpCommandHandler(
    IOtpHasher otpHasher,
    IGenericRepository<OtpCode> repository): ICommandHandler<PersistVerificationOtpCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        PersistVerificationOtpCommand request,
        CancellationToken cancellationToken)
    {

        var (otpHash, otpExpirationDate) = otpHasher.Hash(request.PlainOtp);

        var otpCode = new OtpCode()
        {
            Email = request.Email.Trim().ToUpperInvariant(),
            ExpiresAt = otpExpirationDate,
            CodeHash = otpHash
        };
        await repository.AddAsync(otpCode, cancellationToken);

        return RequestResponse.Ok();
    }
}