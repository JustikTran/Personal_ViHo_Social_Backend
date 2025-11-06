using ViHoBackend.Domains.DTOs.Post;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Repositories.Interfaces
{
    public interface IPostRepository
    {
        IQueryable<ResponsePost> GetPosts();
        Task<object> GetPostById(Guid id);
        Task<object> CreatePost(CreatePostDto postDto);
        Task<object> UpdatePost(UpdatePostDto postDto);
        Task<object> DeletePost(Guid id);
    }
}
