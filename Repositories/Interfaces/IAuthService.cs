using ViHoBackend.Domains.DTOs.Auth;
using ViHoBackend.Domains.DTOs.User;

namespace ViHoBackend.Repositories.Interfaces
{
    public interface IAuthService
    {
        Task<object> Login(LoginDto loginDto);
        Task<object> Register(CreateUserDto userDto);
        Task<object> ForgotPassword(ForgotPasswordDto passwordDto);
    }
}
