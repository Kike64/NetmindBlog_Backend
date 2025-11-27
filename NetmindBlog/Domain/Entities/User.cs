using Microsoft.Extensions.Hosting;
using System.Xml.Linq;

namespace NetmindBlog.Domain.Entities
{
    public class User
    {
        public int IdUser { get; set; }
        public string Name { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public byte[] Hash { get; set; } = null!;
        public byte[] Salt { get; set; } = null!;

        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
