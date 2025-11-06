using ViHoBackend.Domains.DTOs.Follow;

namespace ViHoBackend.Repositories.Interfaces
{
    public interface IFollowRepository
    {
        IQueryable<ResponseFollow> GetFollows();
        Task<object> GetById(Guid id);
        Task<object> CreateFollow(CreateFollowDto followDto);
        Task<object> DeleteFollow(Guid id);
    }
}
