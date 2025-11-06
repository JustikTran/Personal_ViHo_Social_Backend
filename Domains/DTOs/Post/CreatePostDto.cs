using System.ComponentModel.DataAnnotations;
using ViHoBackend.Domains.DTOs.PostImage;
using ViHoBackend.Domains.Validator;

namespace ViHoBackend.Domains.DTOs.Post
{
    public class CreatePostDto
    {
        [IsGuid]
        [Required]
        public string AuthorId { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Public|Private|Friends)$", ErrorMessage = "Visibility must be 'Public', 'Private', or 'Friends'.")]
        public string Visibility { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public List<CreatePostImageDto>? postImageDtos { get; set; }
    }
}
