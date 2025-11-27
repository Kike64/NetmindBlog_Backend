namespace NetmindBlog.Application.DTOs
{
    public class PostDetailDto
    {
        public int IdPost { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public byte[]? BannerImage { get; set; }        
        public DateTime CreatedAt { get; set; }
        public IEnumerable<CommentDto>? Comments { get; set; }
    }
}
