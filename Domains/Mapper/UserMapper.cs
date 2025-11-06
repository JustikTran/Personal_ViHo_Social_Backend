using ViHoBackend.Domains.DTOs.User;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Domains.Mapper
{
    public class UserMapper : Mapper<UserMapper>
    {
        public User ToEntity(CreateUserDto userDto)
        {
            return new User
            {
                Id = Guid.NewGuid(),
                Username = userDto.Username,
                Email = userDto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(userDto.Password),
                Avatar = "",
                Ban = false,
                Deleted = false,
                Verified = false,
                Role = "user",
                CreatedAt = DateTime.UtcNow,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                LastLogin = DateTime.UtcNow
            };
        }

        public ResponseUser ToResponse(User? user)
        {
            if (user == null)
            {
                return null!;
            }

            return new ResponseUser
            {
                Id = user.Id.ToString(),
                Avatar = user.Avatar,
                Bio = user.Bio ?? string.Empty,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role,
                Username = user.Username
            };
        }
    }
}
