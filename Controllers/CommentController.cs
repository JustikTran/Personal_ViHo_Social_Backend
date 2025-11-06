using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Attributes;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using ViHoBackend.Domains.DTOs.Comment;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Controllers
{
    [ODataRouteComponent("comment")]
    [Route("api/comment")]
    [ApiController]
    [Authorize]
    public class CommentController : ODataController
    {
        private readonly ICommentRepository repository;
        public CommentController(ICommentRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        [EnableQuery]
        [AllowAnonymous]
        public ActionResult<IEnumerable<ResponseComment>> GetComments()
        {
            var comments = repository.GetComments();
            if (comments == null) return Ok(new List<ResponseComment>());
            return Ok(comments.AsQueryable());
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out Guid cmtId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Comment id format is incorrect."
                });
            }
            var result = await repository.GetById(cmtId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment([FromBody] CreateCommentDto commentDto)
        {
            var result = await repository.CreateComment(commentDto);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateComment([FromBody] UpdateCommentDto commentDto)
        {
            var result = await repository.UpdateComment(commentDto);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out Guid cmtId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Comment id format is incorrect."
                });
            }
            var result = await repository.DeleteComment(cmtId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }
    }
}
