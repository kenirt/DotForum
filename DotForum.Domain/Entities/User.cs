using DotForum.Domain.Common;

namespace DotForum.Domain.Entities
{
    public class User : Entity<int>
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; }
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<Thread> Threads { get; set; } = new List<Thread>();
    }
}
