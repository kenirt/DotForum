using DotForum.Domain.Common;

namespace DotForum.Domain.Entities;

public class Post : Entity<int>
{
    public string Content { get; set; } = string.Empty;
    public int ThreadId { get; set; }
    public ForumThread Thread { get; set; } = null!;
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? EditedAt { get; set; }
}
