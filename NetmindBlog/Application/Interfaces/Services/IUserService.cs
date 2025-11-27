using NetmindBlog.Application.DTOs;
using NetmindBlog.Domain.Entities;

namespace NetmindBlog.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<User> RegisterAsync(UserRegisterDto dto);
        Task<string?> LoginAsync(UserLoginDto dto);
    }
}
