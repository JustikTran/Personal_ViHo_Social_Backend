using Microsoft.EntityFrameworkCore;
using ViHoBackend.Data;
using ViHoBackend.Domains.DTOs.Comment;
using ViHoBackend.Domains.Mapper;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Repositories.Implements
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext context;
        public CommentRepository(AppDbContext context)
        {
            this.context = context;
        }
        public async Task<object> CreateComment(CreateCommentDto commentDto)
        {
            try
            {
                var comment = CommentMapper.Instance.ToEntity(commentDto);
                context.Comments.Add(comment);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 201,
                    Message = "Create comment successful.",
                    Data = CommentMapper.Instance.ToResponse(comment)
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while create comment."
                };
                throw new BadHttpRequestException("An occurred error while create comment.", 500, err);
            }
        }

        public async Task<object> DeleteComment(Guid id)
        {
            try
            {
                var cmt = await context.Comments.FirstOrDefaultAsync(cmt => cmt.Id == id && cmt.Deleted == false);
                if (cmt == null)
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "Comment does not exist."
                    };
                }

                cmt.Deleted = true;
                context.Comments.Update(cmt);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 200,
                    Message = "Delete comment successful."
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatuCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while delete comment."
                };
                throw new BadHttpRequestException("An occurred error while delete comment.", 500, err);
            }
        }

        public async Task<object> GetById(Guid id)
        {
            try
            {
                var cmt = await context.Comments
                    .FirstOrDefaultAsync(cmt => cmt.Id == id && cmt.Deleted == false);
                if (cmt == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = "Comment does not exist."
                    };
                }
                return new
                {
                    StatusCode = 200,
                    Data = CommentMapper.Instance.ToResponse(cmt)
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatuCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while get comment."
                };
                throw new BadHttpRequestException("An occurred error while get comment.", 500, err);
            }
        }

        public IQueryable<ResponseComment> GetComments()
        {
            try
            {
                var listCmts = context.Comments
                    .Include(cmt => cmt.ChildrenComment)
                    .Where(cmt => cmt.Deleted == false).ToList();
                return listCmts
                    .Select(CommentMapper.Instance.ToResponse)
                    .AsQueryable();
            }
            catch (Exception err)
            {
                return null!;
                throw new BadHttpRequestException("An occurred error while get comments.", 500, err);
            }
        }

        public async Task<object> UpdateComment(UpdateCommentDto commentDto)
        {
            try
            {
                if (!Guid.TryParse(commentDto.Id, out Guid cmtId))
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "Comment id format is incorrect."
                    };
                }
                var cmt = await context.Comments.FirstOrDefaultAsync(cmt => cmt.Id == cmtId && cmt.Deleted == false);
                if (cmt == null)
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "Comment does not exist."
                    };
                }

                cmt.Content = commentDto.Content ?? cmt.Content;

                context.Comments.Update(cmt);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 200,
                    Message = "Update comment successful",
                    Data = CommentMapper.Instance.ToResponse(cmt)
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatuCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while update comment."
                };
                throw new BadHttpRequestException("An occurred error while update comment.", 500, err);
            }
        }
    }
}

