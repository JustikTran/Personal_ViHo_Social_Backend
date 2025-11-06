using ViHoBackend.Domains.DTOs.Like;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Domains.Mapper
{
    public class LikeMapper : Mapper<LikeMapper>
    {
        public Like ToEntity(CreateLikeDto likeDto)
        {
            return new Like()
            {
                Id = Guid.NewGuid(),
                PostId = Guid.Parse(likeDto.PostId),
                CreatedAt = DateTime.UtcNow,
                UserId = Guid.Parse(likeDto.UserId),
            };
        }
    }
}
