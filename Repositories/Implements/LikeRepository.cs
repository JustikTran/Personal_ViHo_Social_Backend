using ViHoBackend.Data;
using ViHoBackend.Domains.DTOs.Like;
using ViHoBackend.Domains.Entities;
using ViHoBackend.Domains.Mapper;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Repositories.Implements
{
    public class LikeRepository : ILikeRepository
    {
        private readonly AppDbContext context;

        public LikeRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<object> CreateLike(CreateLikeDto likeDto)
        {
            try
            {
                var like = LikeMapper.Instance.ToEntity(likeDto);
                context.Likes.Add(like);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 201,
                    Data = like
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while like."
                };

                throw new BadHttpRequestException("An occurred error while like.", 500, err);
            }
        }

        public async Task<object> DeleteLike(Guid id)
        {
            try
            {
                var like = await context.Likes.FindAsync(id);
                if (like == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = $"Does not found like with id {id}"
                    };
                }
                context.Likes.Remove(like);
                await context.SaveChangesAsync();

                return new
                {
                    StatusCode = 200,
                };

            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while delete like."
                };
                throw new BadHttpRequestException("An occurred error while delete like.", 500, err);
            }
        }

        public Task<object> GetLikeById(Guid id)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Like> GetLikes()
        {
            try
            {
                return context.Likes.ToList().AsQueryable();
            }
            catch (Exception err)
            {
                return null!;
                throw new BadHttpRequestException("An occurred error while get likes.", 500, err);
            }
        }
    }
}
