using System.ComponentModel.DataAnnotations;
using ViHoBackend.Domains.Validator;

namespace ViHoBackend.Domains.DTOs.Like
{
    public class CreateLikeDto
    {
        [Required]
        [IsGuid]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [IsGuid]
        public string PostId { get; set; } = string.Empty;
    }
}
