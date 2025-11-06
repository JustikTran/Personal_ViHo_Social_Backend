using ViHoBackend.Domains.DTOs.Follow;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Domains.Mapper
{
    public class FollowMapper : Mapper<FollowMapper>
    {
        public Follow ToEntity(CreateFollowDto followDto)
        {
            return new Follow()
            {
                Id = Guid.NewGuid(),
                FollowerId = Guid.Parse(followDto.FollowerId),
                FollowingId = Guid.Parse(followDto.FollowerId),
                CreatedAt = DateTime.UtcNow,
            };
        }

        public ResponseFollow ToResponse(Follow? follow)
        {
            if (follow == null)
            {
                return null!;
            }
            return new ResponseFollow()
            {
                Id = follow.Id.ToString(),
                FollowerId = follow.FollowerId.ToString(),
                FollowingId = follow.FollowingId.ToString(),
            };
        }
    }
}
