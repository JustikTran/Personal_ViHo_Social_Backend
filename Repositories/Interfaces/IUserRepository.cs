using ViHoBackend.Domains.DTOs.Auth;
using ViHoBackend.Domains.DTOs.User;
using ViHoBackend.Domains.Entities;

namespace ViHoBackend.Repositories.Interfaces
{
    public interface IUserRepository
    {
        IQueryable<ResponseUser> GetUsers();
        Task<object> GetUserById(Guid id);
        Task<object> GetUserByUsername(string username);
        Task<object> GetUserByEmail(string email);
        Task<object> CreateUser(CreateUserDto userDto);
        Task<object> UpdateUser(UpdateUserDto userDto);
        Task<object> ChangePassword(ChangePasswordDto userDto);
        Task<object> Forgotpassword(ForgotPasswordDto forgotPasswordDto);
        Task<object> DeleteUser(Guid id);
        Task<object> BanUser(Guid id);
        Task<object> VerifyEmail(Guid id);
        Task<(int statusCode, string message, User user)> VerifyUser(string username, string password);
    }
}
