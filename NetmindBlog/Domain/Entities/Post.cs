using System.Xml.Linq;

namespace NetmindBlog.Domain.Entities
{
    public class Post
    {
        public int IdPost { get; set; }
        public int IdUser { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public byte[]? BannerImage { get; set; }
        public DateTime CreatedAt { get; set; }

        public User? User { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
