using DotForum.Domain.Common;

namespace DotForum.Domain.Entities;

public class Forum : Entity<int>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<ForumThread> Threads { get; set; } = new List<ForumThread>();
}
