using ViHoBackend.Domains.DTOs.PostImage;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Domains.Mapper
{
    public class PostImageMapper : Mapper<PostImageMapper>
    {
        public PostImage ToEntity(string imageUri)
        {
            return new PostImage
            {
                Id = Guid.NewGuid(),
                ImageUrl = imageUri,
                PostId = Guid.NewGuid(),
            };
        }

        public ResponsePostImage ToResponse(PostImage? postImage)
        {
            if (postImage == null)
                return null!;

            return new ResponsePostImage
            {
                Id = postImage.Id.ToString(),
                PostId = postImage.Id.ToString(),
                ImageUri = postImage.ImageUrl
            };
        }
    }
}
