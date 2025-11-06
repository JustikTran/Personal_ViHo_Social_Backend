using ViHoBackend.Data;
using ViHoBackend.Domains.DTOs.PostImage;
using ViHoBackend.Domains.Entities;
using ViHoBackend.Domains.Mapper;
using ViHoBackend.Repositories.Interfaces;
using ViHoBackend.Repositories.Service;

namespace ViHoBackend.Repositories.Implements
{
    public class PostImageRepository : IPostImageRepository
    {
        private readonly AppDbContext context;
        private readonly CloudinaryService cloudinaryService;
        public PostImageRepository(AppDbContext context, CloudinaryService service)
        {
            this.context = context;
            this.cloudinaryService = service;
        }
        public async Task<PostImage> CreatePostImage(CreatePostImageDto postImageDto)
        {
            try
            {
                var uploadResult = await cloudinaryService.UploadImage(postImageDto.Image!);
                var statusUpload = (int)uploadResult.GetType().GetProperty("StatuCode")?.GetValue(uploadResult, null)!;
                if (statusUpload != 201)
                {
                    return null!;
                }
                var postImage = new PostImage
                {
                    Id = Guid.NewGuid(),
                    ImageUrl = uploadResult.GetType().GetProperty("ImageUri")!.GetValue(uploadResult, null)!.ToString()!,
                };
                return postImage;

            }
            catch (Exception err)
            {
                return null!;
                throw new BadHttpRequestException("An occurred error while create post image.", 500, err);
            }
        }

        public async Task<IEnumerable<PostImage>> CreatePostImages(List<CreatePostImageDto> postImageDtos)
        {
            try
            {
                var postImages = new List<PostImage>();
                foreach (var item in postImageDtos)
                {
                    var postImage = await CreatePostImage(item);
                    postImages.Add(postImage);
                }
                return postImages;
            }
            catch (Exception err)
            {
                return null!;
                throw new BadHttpRequestException("An occurred error while create range post images.", 500, err);
            }
        }

        public async Task<object> DeleteRangePostImage(List<PostImage> postImages)
        {
            try
            {
                foreach (var item in postImages)
                {
                    await cloudinaryService.DeleteImageByUrl(item.ImageUrl);
                }

                context.PostImages.RemoveRange(postImages);
                await context.SaveChangesAsync();

                return new
                {
                    StatusCode = 200,
                    Message = "Delete post image successful."
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while delete post images."
                };
                throw new BadHttpRequestException("An occurred error while delete post images.", 500, err);
            }
        }

        public async Task<object> GetById(Guid id)
        {
            try
            {
                var postImage = await context.PostImages.FindAsync(id);
                if (postImage == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = "Post image does not exist."
                    };
                }
                return new
                {
                    StatusCode = 200,
                    Data = postImage
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while get post images."
                };
                throw new BadHttpRequestException("An occurred error while get post images.", 500, err);
            }
        }

        public IQueryable<ResponsePostImage> GetPostImages()
        {
            try
            {
                return context.PostImages
                    .Select(PostImageMapper.Instance.ToResponse)
                    .ToList()
                    .AsQueryable();
            }
            catch (Exception err)
            {
                return null!;
                throw new BadHttpRequestException("An occurred error while get post images.", 500, err);
            }
        }

        public async Task DeletePostImage(Guid id)
        {
            try
            {
                var postImage = await context.PostImages.FindAsync(id);
                if (postImage == null)
                {
                    throw new BadHttpRequestException("Image does not exist.", 404);
                }
                await cloudinaryService.DeleteImageByUrl(postImage.ImageUrl);
                context.PostImages.Remove(postImage);
                await context.SaveChangesAsync();
            }
            catch (Exception err)
            {
                throw new BadHttpRequestException("An occurred error while delete post image.", 500, err);
            }
        }
    }
}
