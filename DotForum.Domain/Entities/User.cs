namespace DotForum.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.User;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int PostCount { get; set; }
    public int InactivityMinutes { get; set; } = 20;
    public int PostsPerPage { get; set; } = 10;
    public string Theme { get; set; } = "light";
    public string? AvatarPath { get; set; }
    public string? ManualRank { get; set; }
}
