using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Attributes;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using ViHoBackend.Domains.DTOs.PostImage;
using ViHoBackend.Domains.DTOs.User;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Controllers
{
    [ODataRouteComponent("image")]
    [Route("api/image")]
    [ApiController]
    [AllowAnonymous]
    public class PostImageController : ODataController
    {
        private readonly IPostImageRepository repository;
        public PostImageController(IPostImageRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        [EnableQuery]
        public ActionResult<IEnumerable<ResponsePostImage>> GetPostImages()
        {
            var postImages = repository.GetPostImages();
            if (postImages == null) return Ok(new List<ResponsePostImage>());
            return Ok(postImages.AsQueryable());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out var imageId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Image id format is incorrect."
                });
            }
            var result = await repository.GetById(imageId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

    }
}
