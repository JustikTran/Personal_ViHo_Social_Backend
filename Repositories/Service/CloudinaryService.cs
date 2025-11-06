using CloudinaryDotNet;

namespace ViHoBackend.Repositories.Service
{
    public class CloudinaryService
    {
        private readonly Cloudinary cloudinary;
        public CloudinaryService(IConfiguration configuration)
        {

            this.cloudinary = new( new Account
            {
                ApiKey = configuration["CloudinarySettings:ApiKey"],
                ApiSecret = configuration["CloudinarySettings:ApiSecret"],
                Cloud = configuration["CloudinarySettings:CloudName"]
            });
        }

        public async Task<object> UploadImage(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "No file uploaded."
                    };
                }
                await using var stream = file.OpenReadStream();
                var uploadParams = new CloudinaryDotNet.Actions.ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = "ViHo_images" // Optional: specify a folder in Cloudinary
                };
                var uploadResult = cloudinary.Upload(uploadParams);
                if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return new
                    {
                        StatusCode = 201,
                        ImageUrl = uploadResult.SecureUrl.ToString()
                    };
                }
                else
                {
                    return new
                    {
                        StatusCode = (int)uploadResult.StatusCode,
                        Message = "Image upload failed."
                    };
                }
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while upload file."
                };
                throw new BadHttpRequestException("An occurred error while upload file.", 500, err);
            }
        }

        public async Task<object> DeleteImageByUrl(string imageUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "Image URL is required."
                    };
                }

                var uri = new Uri(imageUrl);
                var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);

                int uploadIndex = Array.IndexOf(segments, "upload");
                if (uploadIndex == -1 || uploadIndex + 1 >= segments.Length)
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "Invalid Cloudinary image URL format."
                    };
                }

                var publicIdWithExt = string.Join('/', segments.Skip(uploadIndex + 1));
                var publicId = Path.Combine(
                    Path.GetDirectoryName(publicIdWithExt) ?? string.Empty,
                    Path.GetFileNameWithoutExtension(publicIdWithExt)
                ).Replace("\\", "/");

                var deletionParams = new CloudinaryDotNet.Actions.DeletionParams(publicId);
                var result = await cloudinary.DestroyAsync(deletionParams);

                if (result.Result == "ok")
                {
                    return new
                    {
                        StatusCode = 200,
                        Message = "Image deleted successfully.",
                        PublicId = publicId
                    };
                }

                return new
                {
                    StatusCode = 400,
                    Message = $"Failed to delete image. Cloudinary result: {result.Result}",
                    PublicId = publicId
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An error occurred while deleting the file."
                };
            }
        }

    }
}
