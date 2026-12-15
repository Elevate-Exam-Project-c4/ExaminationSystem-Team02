using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;

namespace exam_system.Infrastructure.AdminSeeding;

public sealed class AdminSeedingOptions
{
    public const string AdminSection = "Admin";

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
