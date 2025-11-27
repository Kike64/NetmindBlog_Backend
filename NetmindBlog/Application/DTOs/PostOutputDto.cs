namespace NetmindBlog.Application.DTOs
{
    public class PostOutputDto
    {
        public int IdPost { get; set; }
        public string UserName { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string ContentPreview { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public int CommentsCount { get; set; }
    }
}
