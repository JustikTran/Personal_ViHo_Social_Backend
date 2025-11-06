using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Attributes;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using ViHoBackend.Domains.DTOs.Post;
using ViHoBackend.Domains.DTOs.PostImage;
using ViHoBackend.Domains.Entities;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Controllers
{
    [ODataRouteComponent("post")]
    [Route("api/post")]
    [ApiController]
    [Authorize]
    public class PostController : ODataController
    {
        private readonly IPostRepository repository;
        public PostController(IPostRepository post)
        {
            this.repository = post;
        }

        [HttpGet]
        [EnableQuery]
        [AllowAnonymous]
        public ActionResult<IEnumerable<ResponsePost>> GetPosts()
        {
            var listPosts = this.repository.GetPosts();
            if (listPosts == null) return Ok(new List<ResponsePost>());
            return Ok(listPosts.AsQueryable());
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPost([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out var postId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Post id format is incorrect."
                });
            }
            var result = await repository.GetPostById(postId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] CreatePostDto postDto)
        {
            var result = await repository.CreatePost(postDto);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePost([FromBody] UpdatePostDto postDto)
        {
            var result = await this.repository.UpdatePost(postDto);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out var postId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Post id format is incorrect."
                });
            }
            var result = await repository.DeletePost(postId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }
    }
}
