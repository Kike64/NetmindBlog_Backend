using Microsoft.EntityFrameworkCore;
using NetmindBlog.Application.Interfaces.Repositories;
using NetmindBlog.Domain.Entities;
using NetmindBlog.Infrastructure.Data;

namespace NetmindBlog.Infrastructure.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext _context;

        public PostRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Post post)
        {
            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
            return post.IdPost;
        }

        public Task<Post?> GetByIdAsync(int id)
        {
            return _context.Posts
                .Include(p => p.User)
                .Include(p => p.Comments)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(x => x.IdPost == id);
        }

        public async Task<IEnumerable<Post>> GetAllAsync()
        {
            return await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Comments)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }
    }
}
