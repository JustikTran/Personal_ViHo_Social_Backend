using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Attributes;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using System.Security.Claims;
using ViHoBackend.Domains.DTOs.User;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Controllers
{
    [ODataRouteComponent("user")]
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : ODataController
    {
        private readonly IUserRepository repository;
        public UserController(IUserRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        [EnableQuery]
        [AllowAnonymous]
        public ActionResult<IEnumerable<ResponseUser>> GetUsers()
        {
            var listUsers = repository.GetUsers();
            if (listUsers == null) return Ok(new List<ResponseUser>());
            return Ok(listUsers.AsQueryable());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out Guid userId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "User id format is incorrect."
                });
            }
            var result = await this.repository.GetUserById(userId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpGet("username={username}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetUserByUsername([FromRoute] string username)
        {
            var result = await repository.GetUserByUsername(username);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpGet("email={email}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetUserByEmail([FromRoute] string email)
        {
            var result = await repository.GetUserByEmail(email);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyToken()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Invalid token."
                });
            }
            if (!Guid.TryParse(userId, out Guid id))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "Id format is incorrect."
                });
            }
            var result = await repository.GetUserById(id);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto userDto)
        {
            var result = await repository.UpdateUser(userDto);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> VerifyEmail([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out Guid userId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "User id format incorrect."
                });
            }
            var result = await repository.VerifyEmail(userId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpPut("ban/id={id}")]
        public async Task<IActionResult> BanUser([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out Guid userId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "User id format incorrect."
                });
            }
            var result = await repository.BanUser(userId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            var result = await repository.ChangePassword(changePasswordDto);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser([FromRoute] string id)
        {
            if (!Guid.TryParse(id, out Guid userId))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "User id format incorrect."
                });
            }
            var result = await repository.DeleteUser(userId);
            var status = (int)result.GetType().GetProperty("StatusCode")?.GetValue(result, null)!;
            return StatusCode(status, result);
        }

    }
}
