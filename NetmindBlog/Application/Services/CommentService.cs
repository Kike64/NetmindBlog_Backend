using NetmindBlog.Application.DTOs;
using NetmindBlog.Application.Interfaces.Repositories;
using NetmindBlog.Application.Interfaces.Services;
using NetmindBlog.Domain.Entities;

namespace NetmindBlog.Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;

        public CommentService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<Comment> CreateCommentAsync(CommentCreateDto dto, int idUser)
        {
            var comment = new Comment
            {
                IdPost = dto.IdPost,
                IdUser = idUser,
                Content = dto.Content,
                CommentedAt = DateTime.UtcNow
            };

            await _commentRepository.CreateAsync(comment);
            return comment;
        }

        public async Task<IEnumerable<Comment>> GetCommentsByPostAsync(int postId)
        {
            return await _commentRepository.GetByPostIdAsync(postId);
        }
    }
}
