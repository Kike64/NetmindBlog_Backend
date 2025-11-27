using Microsoft.EntityFrameworkCore;
using NetmindBlog.Application.Interfaces.Repositories;
using NetmindBlog.Domain.Entities;
using NetmindBlog.Infrastructure.Data;

namespace NetmindBlog.Infrastructure.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext _context;

        public CommentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Comment comment)
        {
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return comment.IdComment;
        }

        public async Task<IEnumerable<Comment>> GetByPostIdAsync(int postId)
        {
            return await _context.Comments
                .Where(c => c.IdPost == postId)
                .Include(c => c.User)
                .OrderByDescending(c => c.CommentedAt)
                .ToListAsync();
        }
    }
}
