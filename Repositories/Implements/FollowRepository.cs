using ViHoBackend.Data;
using ViHoBackend.Domains.DTOs.Follow;
using ViHoBackend.Domains.Mapper;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Repositories.Implements
{
    public class FollowRepository : IFollowRepository
    {
        private readonly AppDbContext context;
        public FollowRepository(AppDbContext context)
        {
            this.context = context;
        }
        public async Task<object> CreateFollow(CreateFollowDto followDto)
        {
            try
            {
                var follow = FollowMapper.Instance.ToEntity(followDto);
                context.Follows.Add(follow);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 201,
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while create follow",
                };
                throw new BadHttpRequestException("An occurred error while create follow", 500, err);
            }
        }

        public async Task<object> DeleteFollow(Guid id)
        {
            try
            {
                var follow = await context.Follows.FindAsync(id);
                if (follow == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = "Follow does not exist."
                    };
                }
                context.Follows.Remove(follow);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 200,
                    Message = "Delete follow successful."
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while delete follow",
                };
                throw new BadHttpRequestException("An occurred error while delete follow", 500, err);
            }
        }

        public Task<object> GetById(Guid id)
        {
            throw new NotImplementedException();
        }

        public IQueryable<ResponseFollow> GetFollows()
        {
            try
            {
                var listFollow = context.Follows.ToList();
                return listFollow
                    .Select(FollowMapper.Instance.ToResponse)
                    .AsQueryable();
            }
            catch (Exception err)
            {
                return null!;
                throw new BadHttpRequestException("An occurred error while get follows", 500, err);
            }
        }
    }
}
