using NetmindBlog.Domain.Entities;

namespace NetmindBlog.Application.Interfaces.Repositories
{
    public interface ICommentRepository
    {
        Task<int> CreateAsync(Comment comment);
        Task<IEnumerable<Comment>> GetByPostIdAsync(int postId);
    }
}
