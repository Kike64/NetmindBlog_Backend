using NetmindBlog.Domain.Entities;

namespace NetmindBlog.Application.Interfaces.Repositories
{
    public interface IPostRepository
    {
        Task<int> CreateAsync(Post post);
        Task<Post?> GetByIdAsync(int id);
        Task<IEnumerable<Post>> GetAllAsync();
    }
}
