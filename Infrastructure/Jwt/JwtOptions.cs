using System.ComponentModel.DataAnnotations;

namespace exam_system.Infrastructure.Jwt
{
    public class JwtOptions
    {
        public static string JwtSection => "Jwt";

        [Required]
        public string Key { get; set; } = string.Empty;

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        [Required, Range(15, 60, ErrorMessage = "Expiry minutes must be a between 15 and 60 minutes.")]
        public int ExpiryMinutes { get; set; } 

        [Required, Range(1, 30, ErrorMessage = "Refresh token expiry days must be a between 1 week and 1 month.")]
        public int RefreshTokenExpiryDays { get; set; }

    }
}
