using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ViHoBackend.Data;
using ViHoBackend.Domains.DTOs.Post;
using ViHoBackend.Domains.Mapper;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Repositories.Implements
{
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext context;
        private readonly IPostImageRepository postImageRepository;
        public PostRepository(AppDbContext context, IPostImageRepository postImageRepository)
        {
            this.context = context;
            this.postImageRepository = postImageRepository;
        }
        public async Task<object> CreatePost(CreatePostDto postDto)
        {
            try
            {
                var post = PostMapper.Instance.ToEntity(postDto);
                if (!postDto.postImageDtos.IsNullOrEmpty())
                {
                    var postImages = await postImageRepository.CreatePostImages(postDto.postImageDtos!);
                    post.PostImages = postImages.ToList();
                }
                context.Posts.Add(post);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 201,
                    Message = "Create post successful.",
                    Data = post.Id
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while create post."
                };
                throw new BadHttpRequestException("An occurred error while create post.", 500, err);
            }
        }

        public async Task<object> DeletePost(Guid id)
        {
            try
            {
                var post = await context.Posts
                    .Include(post => post.PostImages)
                    .FirstOrDefaultAsync(post => post.Id == id);
                if (post == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = "Post does not found."
                    };
                }
                await postImageRepository.DeleteRangePostImage(post.PostImages.ToList());

                context.Posts.Remove(post);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 200,
                    Message = "Delete post successful."
                };
            }
            catch (Exception err)
            {
                //return new
                //{
                //    StatusCode = 500,
                //    Error = err.Message,
                //    Message = "An occurred error while delete post."
                //};
                throw new BadHttpRequestException("An occurred error while delete post.", 500, err);
            }
        }

        public async Task<object> GetPostById(Guid id)
        {
            try
            {
                var post = await context.Posts.FindAsync(id);
                return new
                {
                    StatusCode = 200,
                    Message = $"Find post {id} successful.",
                    Data = PostMapper.Instance.ToResponse(post)
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Messgae = $"An occurred error while get post id {id}"
                };
                throw new BadHttpRequestException($"An occurred error while get post id {id}", 500, err);
            }
        }

        public IQueryable<ResponsePost> GetPosts()
        {
            try
            {
                var listPosts = context.Posts
                    .Include(post => post.PostImages)
                    .ToList();
                return listPosts
                    .Select(PostMapper.Instance.ToResponse)
                    .AsQueryable();
            }
            catch (Exception err)
            {
                return null!;
                throw new BadHttpRequestException("An occurred error while get posts", 500, err);
            }
        }

        public async Task<object> UpdatePost(UpdatePostDto postDto)
        {
            try
            {
                if (!Guid.TryParse(postDto.Id, out Guid postId))
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "Post id format is incorrect."
                    };
                }
                var post = await context.Posts.FindAsync(postId);
                if (post == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = "Does not found post."
                    };
                }

                post.Content = postDto.Content;
                post.Visibility = postDto.Visibility;

                context.Posts.Update(post);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 200,
                    Message = "Update post successful.",
                    Data = PostMapper.Instance.ToResponse(post)
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while update post."
                };
                throw new BadHttpRequestException("An occurred error while update post.", 500, err);
            }
        }
    }
}
