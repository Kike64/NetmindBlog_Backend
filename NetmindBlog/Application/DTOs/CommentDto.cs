namespace NetmindBlog.Application.DTOs
{
    public class CommentDto
    {
        public int IdComment { get; set; }
        public int IdPost { get; set; }
        public string UserName { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime CommentedAt { get; set; }

    }
}
