using ViHoBackend.Domains.DTOs.Post;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Domains.Mapper
{
    public class PostMapper : Mapper<PostMapper>
    {
        public Post ToEntity(CreatePostDto postDto)
        {
            return new Post()
            {
                Id = Guid.NewGuid(),
                AuthorId = Guid.Parse(postDto.AuthorId),
                Content = postDto.Content,
                Visibility = postDto.Visibility,
                CreatedAt = DateTime.UtcNow,
            };
        }

        public ResponsePost ToResponse(Post? post)
        {
            if (post == null)
            {
                return null!;
            }
            return new ResponsePost()
            {
                Id = post.Id.ToString(),
                AuthorId = post.AuthorId.ToString(),
                Content = post.Content,
                Visibility = post.Visibility,
                CreatedAt = post.CreatedAt,
                //PostImages = post.PostImages
                //.Select(PostImageMapper.Instance.ToResponse).ToList()
            };
        }
    }
}
