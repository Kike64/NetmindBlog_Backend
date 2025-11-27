using NetmindBlog.Application.DTOs;
using NetmindBlog.Application.Interfaces.Repositories;
using NetmindBlog.Application.Interfaces.Services;
using NetmindBlog.Domain.Entities;

namespace NetmindBlog.Application.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;

        public PostService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public async Task<Post> CreatePostAsync(PostCreateDto dto, int idUser)
        {
            var post = new Post
            {
                IdUser = idUser,
                Title = dto.Title,
                Content = dto.Content,
                BannerImage = dto.BannerImage,
                CreatedAt = DateTime.UtcNow
            };

            await _postRepository.CreateAsync(post);
            return post;
        }

        public async Task<IEnumerable<Post>> GetRecentPostsAsync()
        {
            return await _postRepository.GetAllAsync();
        }

        public async Task<Post?> GetPostByIdAsync(int id)
        {
            return await _postRepository.GetByIdAsync(id);
        }
    }
}