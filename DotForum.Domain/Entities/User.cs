using DotForum.Domain.Common;

namespace DotForum.Domain.Entities;

public class User : Entity<int>
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.User;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int PostCount { get; set; }
    public int InactivityMinutes { get; set; } = 20;
    public int PostsPerPage { get; set; } = 10;
    public string Theme { get; set; } = "light";
    public string? AvatarPath { get; set; }
    public string? ManualRank { get; set; }

    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Thread> Threads { get; set; } = new List<Thread>();
}
