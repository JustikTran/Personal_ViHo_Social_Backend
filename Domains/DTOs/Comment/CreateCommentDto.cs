using System.ComponentModel.DataAnnotations;
using ViHoBackend.Domains.Validator;

namespace ViHoBackend.Domains.DTOs.Comment
{
    public class CreateCommentDto
    {
        [Required]
        [IsGuid]
        public string UserId { get; set; } = string.Empty;
        [Required]
        [IsGuid]
        public string PostId { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Content { get; set; } = string.Empty;

        [IsGuid]
        public string? ParentId { get; set; }
    }
}
