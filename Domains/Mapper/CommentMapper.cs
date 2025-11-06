using ViHoBackend.Domains.DTOs.Comment;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Domains.Mapper
{
    public class CommentMapper : Mapper<CommentMapper>
    {
        public Comment ToEntity(CreateCommentDto commentDto)
        {
            return new Comment()
            {
                Id = Guid.NewGuid(),
                Content = commentDto.Content,
                CreatedAt = DateTime.UtcNow,
                ParentId = string.IsNullOrEmpty(commentDto.ParentId) ?
                Guid.Empty : Guid.Parse(commentDto.ParentId),
                PostId = Guid.Parse(commentDto.PostId),
                UserId = Guid.Parse(commentDto.UserId),
                Deleted = false
            };
        }

        public ResponseComment ToResponse(Comment? comment)
        {
            if (comment == null)
            {
                return null!;
            }
            return new ResponseComment()
            {
                Id = comment.Id.ToString(),
                Content = comment.Content,
                ParentId = comment.ParentId.ToString(),
                CreatedAt = comment.CreatedAt,
                PostId = comment.PostId.ToString(),
                UserId = comment.UserId.ToString(),
            };
        }
    }
}
