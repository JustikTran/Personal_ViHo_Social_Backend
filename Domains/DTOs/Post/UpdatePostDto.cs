using System.ComponentModel.DataAnnotations;
using ViHoBackend.Domains.Validator;

namespace ViHoBackend.Domains.DTOs.Post
{
    public class UpdatePostDto
    {
        [Required]
        [IsGuid]
        public string Id { get; set; }  = string.Empty;

        [Required]
        [RegularExpression("^(Public|Private|Friends)$", ErrorMessage = "Visibility must be 'Public', 'Private', or 'Friends'.")]
        public string Visibility { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
