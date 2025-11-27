namespace NetmindBlog.Domain.Entities
{
    public class Comment
    {
        public int IdComment { get; set; }
        public int IdPost { get; set; }
        public int IdUser { get; set; }
        public string Content { get; set; } = null!;
        public DateTime CommentedAt { get; set; }

        public Post? Post { get; set; }
        public User? User { get; set; }
    }
}
