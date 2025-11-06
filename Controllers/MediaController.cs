using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using ViHoBackend.Repositories.Service;

namespace ViHoBackend.Controllers
{
    [Route("api/media")]
    [ApiController]
    public class MediaController : ControllerBase
    {
        private readonly CloudinaryService service;
        public MediaController(CloudinaryService service)
        {
            this.service = service;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> UpdloadImage([FromBody] IFormFile file)
        {
            if (file == null)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Invalid data request."
                });
            }
            var result = await service.UploadImage(file);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteImage([FromBody] Image image)
        {
            var result = await service.DeleteImageByUrl(image.ImageUri);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }
    }

    public class Image
    {
        [Required]
        public string ImageUri { get; set; } = string.Empty;
    }
}
