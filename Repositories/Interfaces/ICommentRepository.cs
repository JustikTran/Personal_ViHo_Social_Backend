using ViHoBackend.Domains.DTOs.Comment;

namespace ViHoBackend.Repositories.Interfaces
{
    public interface ICommentRepository
    {
        IQueryable<ResponseComment> GetComments();
        Task<object> GetById(Guid id);
        Task<object> CreateComment(CreateCommentDto commentDto);
        Task<object> UpdateComment(UpdateCommentDto commentDto);
        Task<object> DeleteComment(Guid id);
    }
}
