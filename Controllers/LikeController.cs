using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Attributes;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using ViHoBackend.Domains.DTOs.Like;
using ViHoBackend.Domains.DTOs.PostImage;
using ViHoBackend.Domains.Entities;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Controllers
{
    [ODataRouteComponent("like")]
    [Route("api/like")]
    [ApiController]
    [Authorize]
    public class LikeController : ODataController
    {
        private readonly ILikeRepository repository;
        public LikeController(ILikeRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        [EnableQuery]
        [AllowAnonymous]
        public ActionResult<IEnumerable<Like>> GetLikes()
        {
            var listLikes = repository.GetLikes();
            if (listLikes == null) return Ok(new List<Like>());
            return Ok(listLikes.AsQueryable());
        }

        [HttpPost]
        public async Task<IActionResult> CreateLike(CreateLikeDto likeDto)
        {
            var result = await repository.CreateLike(likeDto);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLike([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out Guid likeId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Id format is incorrect."
                });
            }
            var result = await repository.DeleteLike(likeId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }
    }
}
