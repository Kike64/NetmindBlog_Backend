namespace NetmindBlog.Application.DTOs
{
    public class CommentCreateDto
    {
        public int IdPost { get; set; }
        public string Content { get; set; } = null!;
    }
}
