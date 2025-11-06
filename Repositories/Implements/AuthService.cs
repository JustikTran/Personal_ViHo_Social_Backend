using ViHoBackend.Domains.DTOs.Auth;
using ViHoBackend.Domains.DTOs.User;
using ViHoBackend.Repositories.Interfaces;
using ViHoBackend.Repositories.Service;

namespace ViHoBackend.Repositories.Implements
{
    public class AuthService : IAuthService
    {
        private readonly TokenGenerator generator;
        private readonly IUserRepository userRepository;
        public AuthService(TokenGenerator generator, IUserRepository userRepository)
        {
            this.generator = generator;
            this.userRepository = userRepository;
        }
        public async Task<object> ForgotPassword(ForgotPasswordDto passwordDto)
        {
            try
            {
                var result = await userRepository.Forgotpassword(passwordDto);
                return result;
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    ErrorMessage = err.Message,
                    Message = "An occurred error while change new password."
                };
                throw new BadHttpRequestException("An occurred error while change new password", 500, err);
            }
        }

        public async Task<object> Login(LoginDto loginDto)
        {
            try
            {
                var verify = await userRepository.VerifyUser(loginDto.Username, loginDto.Password);
                if (verify.statusCode == 200)
                {
                    var token = generator.GetToken(verify.user);
                    return new
                    {
                        StatusCode = 200,
                        AccessToken = token,
                    };
                }
                else
                {
                    return new
                    {
                        StatusCode = verify.statusCode,
                        Message = verify.message
                    };
                }
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while login."
                };
                throw new BadHttpRequestException("An occurred error while login", 500, err);
            }
        }

        public async Task<object> Register(CreateUserDto userDto)
        {
            try
            {
                var result = await userRepository.CreateUser(userDto);
                return result;
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while create new user."
                };
                throw new BadHttpRequestException("An occurred error while create new user.", 500, err);
            }
        }
    }
}
