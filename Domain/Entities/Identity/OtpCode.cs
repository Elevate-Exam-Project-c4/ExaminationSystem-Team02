using exam_system.Common.Enums.Otp;
using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Identity;

public class OtpCode : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;

    public bool IsUsed { get; set; }
    public bool IsResend{ get; set; }
    
    public int AttemptCount { get; set; }
    public OtpPurpose Purpose{ get; set; }
    public DateTime ExpiresAt { get; set; }
}
