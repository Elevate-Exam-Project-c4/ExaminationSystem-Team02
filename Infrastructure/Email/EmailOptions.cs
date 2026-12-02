using System.ComponentModel.DataAnnotations;

namespace exam_system.Infrastructure.Email;

public class EmailOptions
{
    public const string EmailSection = "Email";

    [Required]
    public string Host { get; set; } = null!;
    [Required]
    public int Port { get; set; }
    [Required]
    public string SenderName { get; set; } = null!;
    [Required]
    public string SenderEmail { get; set; } = null!;
    [Required]
    public string Username { get; set; } = null!;
    [Required]
    public string Password { get; set; } = null!;
}
