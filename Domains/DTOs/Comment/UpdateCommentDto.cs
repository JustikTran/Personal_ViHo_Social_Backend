using System.ComponentModel.DataAnnotations;
using ViHoBackend.Domains.Validator;

namespace ViHoBackend.Domains.DTOs.Comment
{
    public class UpdateCommentDto : CreateCommentDto
    {
        [Required]
        [IsGuid]
        public string Id { get; set; } = string.Empty;
    }
}
