using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetmindBlog.Application.DTOs;
using NetmindBlog.Application.Interfaces.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace NetmindBlog.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] PostCreateDto dto)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null) return Unauthorized();

                var userNameClaim = User.Claims.FirstOrDefault(c => c.Type == "username");

                int idUser = int.Parse(userIdClaim.Value);
                string userName = userNameClaim?.Value ?? "Unknown";

                var post = await _postService.CreatePostAsync(dto, idUser);
                return Ok(new PostOutputDto
                {
                    IdPost = post.IdPost,
                    Title = post.Title,
                    ContentPreview = post.Content.Length > 100 ? post.Content.Substring(0, 100) + "..." : post.Content,
                    UserName = userName,
                    CreatedAt = post.CreatedAt,
                    CommentsCount = 0
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al crear post" });
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetRecentPosts()
        {
            try
            {
                var posts = await _postService.GetRecentPostsAsync();
                var result = posts.Select(p => new PostOutputDto
                {
                    IdPost = p.IdPost,
                    Title = p.Title,
                    ContentPreview = p.Content.Length > 100 ? p.Content.Substring(0, 100) + "..." : p.Content,
                    UserName = p.User.UserName,
                    CreatedAt = p.CreatedAt,
                    CommentsCount = p.Comments.Count
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener posts"});
            }
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPostById(int id)
        {
            try
            {
                var post = await _postService.GetPostByIdAsync(id);
                if (post == null)
                    return NotFound(new { message = "Post no encontrado" });

                var postDto = new PostDetailDto
                {
                    IdPost = post.IdPost,
                    Title = post.Title,
                    Content = post.Content,
                    UserName = post.User.UserName,
                    BannerImage = post.BannerImage,
                    CreatedAt = post.CreatedAt,
                    Comments = post.Comments?.Select(c => new CommentDto
                    {
                        IdComment = c.IdComment,
                        IdPost = c.IdPost,
                        UserName = c.User.UserName,
                        Content = c.Content,
                        CommentedAt = c.CommentedAt
                    })
                };

                return Ok(postDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener post" });
            }
        }
    }
}