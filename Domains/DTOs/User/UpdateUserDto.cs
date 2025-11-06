using System.ComponentModel.DataAnnotations;
using ViHoBackend.Domains.Validator;

namespace ViHoBackend.Domains.DTOs.User
{
    public class UpdateUserDto
    {
        [Required]
        [IsGuid]
        public string Id { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? Avatar { get; set; }
        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string LastName { get; set; } = string.Empty;
        public DateTime LastLogin { get; set; }
    }
}
