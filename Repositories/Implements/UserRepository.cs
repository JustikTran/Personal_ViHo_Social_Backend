using Microsoft.EntityFrameworkCore;
using ViHoBackend.Data;
using ViHoBackend.Domains.DTOs.Auth;
using ViHoBackend.Domains.DTOs.User;
using ViHoBackend.Domains.Entities;
using ViHoBackend.Domains.Mapper;
using ViHoBackend.Repositories.Interfaces;

namespace ViHoBackend.Repositories.Implements
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext context;

        public UserRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<object> BanUser(Guid id)
        {
            try
            {
                var user = await context.Users.FirstOrDefaultAsync(u => u.Id == id && u.Deleted == false);
                if (user == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = "User does not found."
                    };
                }
                user.Ban = true;
                context.Users.Update(user);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 200,
                    Message = $"Ban user with id - {id} successful."
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 0,
                    Error = err.Message,
                    Message = "An occurred error while ban user"
                };
                throw new BadHttpRequestException("An occurred error while ban user.", 500, err);
            }
        }

        public async Task<object> ChangePassword(ChangePasswordDto userDto)
        {
            try
            {
                if (Guid.TryParse(userDto.Id, out Guid userId))
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "Invalid user id format."
                    };
                }
                var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.Deleted == false);

                if (user == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = "Account does not exist."
                    };
                }

                if (!BCrypt.Net.BCrypt.Verify(userDto.CurrentPassword, user.Password))
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "Current password is incorrect."
                    };
                }

                user.Password = BCrypt.Net.BCrypt.HashPassword(userDto.NewPassword);
                context.Users.Update(user);
                await context.SaveChangesAsync();

                return new
                {
                    StatusCode = 200,
                    Message = "Update new password successful."
                };
            }
            catch (Exception err)
            {
                return new { };
                throw new BadHttpRequestException("An occurred error while change password of user.", 500, err);
            }
        }

        public async Task<object> CreateUser(CreateUserDto userDto)
        {
            try
            {
                User user = UserMapper.Instance.ToEntity(userDto);
                context.Users.Add(user);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 201,
                    Message = "Create new user successful."
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while create user."
                };
                throw new BadHttpRequestException("An occurred error while create user.", 500, err);
            }
        }

        public async Task<object> DeleteUser(Guid id)
        {
            try
            {
                var user = await context.Users.FirstOrDefaultAsync(u => u.Id == id && u.Deleted == false);
                if (user == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = "Account does not exist."
                    };
                }
                user.Deleted = true;
                context.Users.Update(user);
                await context.SaveChangesAsync();

                return new
                {
                    StatusCode = 200,
                    Message = "Delete user successful."
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occuured error while delete user."
                };

                throw new BadHttpRequestException("An occurred error while delete user.", 500, err);
            }
        }

        public async Task<object> Forgotpassword(ForgotPasswordDto forgotPasswordDto)
        {
            try
            {
                var user = await context.Users
                    .FirstOrDefaultAsync(u => u.Username.ToLower() == forgotPasswordDto.Username.ToLower());
                if (user == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = $"Does not find user have username {forgotPasswordDto.Username}"
                    };
                }
                if (user.Ban)
                {
                    return new
                    {
                        StatusCode = 403,
                        Message = "The use is banned."
                    };
                }

                user.Password = BCrypt.Net.BCrypt.HashPassword(forgotPasswordDto.Password);
                context.Users.Update(user);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 200,
                    Message = "Change new password successful."
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while update user's password."
                };
                throw new BadHttpRequestException("An occurred error while update user's password.", 500, err);
            }
        }

        public async Task<object> GetUserByEmail(string email)
        {
            try
            {
                var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email && u.Deleted == false);
                if (user == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = $"Does not found user with email {email}"
                    };
                }
                else
                {
                    return new
                    {
                        StatusCode = 200,
                        Data = UserMapper.Instance.ToResponse(user)
                    };
                }
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while get user by email."
                };
                throw new BadHttpRequestException("An occurred error while get user by email", 500, err);
            }
        }

        public async Task<object> GetUserById(Guid id)
        {
            try
            {
                var user = await context.Users
                    .FirstOrDefaultAsync(u => u.Id == id && u.Deleted == false);

                if (user == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = $"Does not found user with id {id}"
                    };
                }
                else
                {
                    return new
                    {
                        StatusCode = 200,
                        Data = UserMapper.Instance.ToResponse(user)
                    };
                }

            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = $"An occurred error while get user with id {id}"
                };
                throw new BadHttpRequestException($"An occurred error while get user with id {id}", 500, err);
            }
        }

        public async Task<object> GetUserByUsername(string username)
        {
            try
            {
                var user = await context.Users
                    .FirstOrDefaultAsync(u => u.Username == username && u.Deleted == false);

                if (user == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = $"Does not found user with username {username}"
                    };
                }
                else
                {
                    return new
                    {
                        StatusCode = 200,
                        Data = UserMapper.Instance.ToResponse(user)
                    };
                }
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = $"An occurred error while get user with username {username}"
                };
                throw new BadHttpRequestException($"An occurred error while get user with username {username}", 500, err);
            }
        }

        public IQueryable<ResponseUser> GetUsers()
        {
            try
            {
                var listUsers = context.Users.Where(u => u.Deleted == false).ToList();
                return listUsers.Select(UserMapper.Instance.ToResponse).AsQueryable();
            }
            catch (Exception err)
            {
                return null!;
                throw new BadHttpRequestException("An occurred error while get list users.", 500, err);
            }
        }

        public async Task<object> UpdateUser(UpdateUserDto userDto)
        {
            try
            {
                if (!Guid.TryParse(userDto.Id, out Guid userId))
                {
                    return new
                    {
                        StatusCode = 400,
                        Message = "User's id format is incorrect."
                    };
                }
                var user = await context.Users
                    .FirstOrDefaultAsync(u => u.Id == userId && u.Deleted == false);

                if (user == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = "User does not exist."
                    };
                }

                user.FirstName = userDto.FirstName ?? user.FirstName;
                user.LastName = userDto.LastName ?? user.LastName;
                user.Bio = userDto.Bio ?? user.Bio;
                user.Avatar = userDto.Avatar ?? user.Avatar;

                context.Users.Update(user);
                await context.SaveChangesAsync();

                return new
                {
                    StatusCode = 200,
                    Data = UserMapper.Instance.ToResponse(user)
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while update user"
                };
                throw new BadHttpRequestException("An occurred error while update user", 500, err);
            }
        }

        public async Task<object> VerifyEmail(Guid id)
        {
            try
            {
                var user = await context.Users
                    .FirstOrDefaultAsync(u => u.Id == id && u.Deleted == false);
                if (user == null)
                {
                    return new
                    {
                        StatusCode = 404,
                        Message = $"Does not found user with id {id}"
                    };
                }

                user.Verified = true;
                context.Users.Update(user);
                await context.SaveChangesAsync();
                return new
                {
                    StatusCode = 200,
                    Message = "Verfify user's email successful."
                };
            }
            catch (Exception err)
            {
                return new
                {
                    StatusCode = 500,
                    Error = err.Message,
                    Message = "An occurred error while verify user's email."
                };
                throw new BadHttpRequestException("An occurred error while verify user's email.", 500, err);
            }
        }

        public async Task<(int statusCode, string message, User user)> VerifyUser(string username, string password)
        {
            try
            {
                var user = await context.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower() && u.Deleted == false);
                if (user == null)
                {
                    return (statusCode: 404, message: $"Does not found user with username {username}", user: null!);
                }
                if (user.Ban)
                {
                    return (statusCode: 403, message: $"User was banned.", user: null!);
                }
                if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
                {
                    return (statusCode: 401, message: "Username or password is incorrect.", user: null!);
                }
                else
                {
                    return (statusCode: 200, message: "Verify user successful.", user: user);
                }
            }
            catch (Exception err)
            {
                return (statusCode: 500, message: err.Message, user: null!);
                throw new BadHttpRequestException("An occurred error while verify user.", 500, err);
            }
        }
    }
}
