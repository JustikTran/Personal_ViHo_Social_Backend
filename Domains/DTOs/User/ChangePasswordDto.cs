using System.ComponentModel.DataAnnotations;
using ViHoBackend.Domains.Validator;

namespace ViHoBackend.Domains.DTOs.User
{
    public class ChangePasswordDto
    {
        [Required]
        [IsGuid]
        public string Id { get; set; } = string.Empty;

        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [StringLength(32, MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,32}$",
            ErrorMessage = "Password must be at least 8 characters long and include at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
