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
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateComment([FromBody] CommentCreateDto dto)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null) return Unauthorized();

                var userNameClaim = User.Claims.FirstOrDefault(c => c.Type == "username");

                int idUser = int.Parse(userIdClaim.Value);
                string userName = userNameClaim?.Value ?? "Unknown";

                var comment = await _commentService.CreateCommentAsync(dto, idUser);

                var commentDto = new CommentDto
                {
                    IdComment = comment.IdComment,
                    IdPost = comment.IdPost,
                    UserName = userName,
                    Content = comment.Content,
                    CommentedAt = comment.CommentedAt
                };

                return Ok(commentDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al crear comentario" });
            }
        }
    }
}