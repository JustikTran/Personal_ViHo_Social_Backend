using System.ComponentModel.DataAnnotations;

namespace ViHoBackend.Domains.DTOs.Auth
{
    public class ForgotPasswordDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(32, MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,32}$",
            ErrorMessage = "Password must be at least 8 characters long and include at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string Password { get; set; } = string.Empty;
    }
}
