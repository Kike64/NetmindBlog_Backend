using NetmindBlog.Application.DTOs;
using NetmindBlog.Domain.Entities;

namespace NetmindBlog.Application.Interfaces.Services
{
    public interface ICommentService
    {
        Task<Comment> CreateCommentAsync(CommentCreateDto dto, int idUser);
        Task<IEnumerable<Comment>> GetCommentsByPostAsync(int postId);
    }
}
