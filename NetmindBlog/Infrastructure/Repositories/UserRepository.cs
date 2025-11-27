using Microsoft.EntityFrameworkCore;
using NetmindBlog.Application.Interfaces.Repositories;
using NetmindBlog.Domain.Entities;
using NetmindBlog.Infrastructure.Data;
using System;

namespace NetmindBlog.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user.IdUser;
        }

        public Task<User?> GetByIdAsync(int id)
        {
            return _context.Users.FirstOrDefaultAsync(x => x.IdUser == id);
        }

        public Task<User?> GetByUsernameAsync(string username)
        {
            return _context.Users.FirstOrDefaultAsync(x => x.UserName == username);
        }
    }
}
