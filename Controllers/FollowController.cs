using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Attributes;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using ViHoBackend.Domains.DTOs.Follow;
using ViHoBackend.Domains.DTOs.PostImage;
using ViHoBackend.Domains.Entities;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Controllers
{
    [ODataRouteComponent("follow")]
    [Route("api/follow")]
    [ApiController]
    [Authorize]
    public class FollowController : ODataController
    {
        private readonly IFollowRepository repository;
        public FollowController(IFollowRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        [EnableQuery]
        [AllowAnonymous]
        public ActionResult<IEnumerable<ResponseFollow>> GetFollows()
        {
            var listFollows = repository.GetFollows();
            if (listFollows == null) return Ok(new List<ResponseFollow>());
            return Ok(listFollows.AsQueryable());
        }

        [HttpPost]
        public async Task<IActionResult> CreateFollow([FromBody] CreateFollowDto followDto)
        {
            var result = await repository.CreateFollow(followDto);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFollow([FromRoute]string id)
        {
            if(!Guid.TryParse(id, out Guid flId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Follow id format is incorrect."
                });
            }
            var result = await repository.DeleteFollow(flId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }
    }
}
