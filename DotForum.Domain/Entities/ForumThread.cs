using DotForum.Domain.Common;

namespace DotForum.Domain.Entities;

public class ForumThread : Entity<int>
{
    public string Title { get; set; } = string.Empty;
    public bool IsPinned { get; set; }
    public int ForumId { get; set; }
    public Forum Forum { get; set; } = null!;
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}
