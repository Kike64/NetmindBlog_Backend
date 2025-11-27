using NetmindBlog.Application.DTOs;
using NetmindBlog.Domain.Entities;

namespace NetmindBlog.Application.Interfaces.Services
{
    public interface IPostService
    {
        Task<Post> CreatePostAsync(PostCreateDto dto, int idUser);
        Task<IEnumerable<Post>> GetRecentPostsAsync();
        Task<Post?> GetPostByIdAsync(int id);
    }
}
