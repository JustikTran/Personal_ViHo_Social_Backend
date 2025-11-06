using ViHoBackend.Domains.DTOs.PostImage;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Repositories.Interfaces
{
    public interface IPostImageRepository
    {
        IQueryable<ResponsePostImage> GetPostImages();
        Task<object> GetById(Guid id);
        Task<PostImage> CreatePostImage(CreatePostImageDto postImageDto);
        Task<IEnumerable<PostImage>> CreatePostImages(List<CreatePostImageDto> postImageDtos);
        Task DeletePostImage(Guid id);
        Task<object> DeleteRangePostImage(List<PostImage> postImages);
    }
}
