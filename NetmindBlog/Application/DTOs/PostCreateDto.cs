namespace NetmindBlog.Application.DTOs
{
    public class PostCreateDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public byte[]? BannerImage { get; set; }
    }
}
