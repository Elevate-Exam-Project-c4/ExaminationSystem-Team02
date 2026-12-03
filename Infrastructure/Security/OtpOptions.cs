using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel.DataAnnotations;

namespace exam_system.Infrastructure.Security;

public sealed class OtpOptions
{
    public const string OtpSection = "Otp";


    [Required, MinLength(10, ErrorMessage ="Otp secret key must be at least 10 characters.")]
    public string SecretKey { get; set; } = string.Empty;

    [Required]
    public int ExpirationMinutes { get; set; }

    [Required]
    public int ResendCooldownSeconds { get; set; }

    [Required, Range(5,5, ErrorMessage ="Max Attempts should be 5 times.")]
    public int MaxAttempts { get; set; }
}
