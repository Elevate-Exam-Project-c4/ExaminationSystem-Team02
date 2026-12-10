using System.ComponentModel.DataAnnotations;

namespace exam_system.Features.Identity.Login.Options;

public class LoginOptions
{
    public const string LoginSection = "Login";
    [Required]
    public int MaxFailedLoginAttempts { get; set; }

    [Required]
    public int LockedoutDurationInMinutes { get; set; }

}
