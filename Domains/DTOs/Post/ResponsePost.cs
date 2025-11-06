using ViHoBackend.Domains.DTOs.PostImage;

namespace ViHoBackend.Domains.DTOs.Post
{
    public class ResponsePost
    {
        public string Id { get; set; } = string.Empty;
        public string AuthorId { get; set; } = string.Empty;
        public string Visibility { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public List<ResponsePostImage>? PostImages { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
