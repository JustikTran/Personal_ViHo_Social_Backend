using ViHoBackend.Domains.DTOs.Like;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Repositories.Interfaces
{
    public interface ILikeRepository
    {
        IQueryable<Like> GetLikes();
        Task<object> GetLikeById(Guid id);
        Task<object> CreateLike(CreateLikeDto likeDto);
        Task<object> DeleteLike(Guid id);
    }
}
