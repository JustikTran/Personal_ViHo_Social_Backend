using System.ComponentModel.DataAnnotations;
using ViHoBackend.Domains.Validator;

namespace ViHoBackend.Domains.DTOs.Follow
{
    public class CreateFollowDto
    {
        [Required]
        [IsGuid]
        public string FollowerId { get; set; } = string.Empty;

        [Required]
        [IsGuid]
        public string FollowingId { get; set; } = string.Empty;

    }
}
