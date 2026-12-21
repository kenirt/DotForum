using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Thread = DotForum.Domain.Entities.Thread;

namespace DotForum.Infrastructure.Data;

public class DbSeeder
{
    private readonly ForumDbContext _context;
    private readonly IPasswordHasher _hasher;
    private readonly IConfiguration _configuration;

    public DbSeeder(ForumDbContext context, IPasswordHasher hasher, IConfiguration configuration)
    {
        _context = context;
        _hasher = hasher;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        await _context.Database.MigrateAsync();

        var username = _configuration["AdminSeed:Username"];
        var email = _configuration["AdminSeed:Email"];
        var password = _configuration["AdminSeed:Password"];

        if (
            string.IsNullOrWhiteSpace(username)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password)
        )
        {
            throw new InvalidOperationException("Brak konfiguracji początkowego administratora.");
        }

        var admin = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        if (admin is null)
        {
            admin = new User
            {
                Username = username,
                Email = email,
                Role = Roles.Admin,
            };

            admin.PasswordHash = _hasher.Hash(admin, password);

            _context.Users.Add(admin);
            await _context.SaveChangesAsync();
        }

        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "General");

        if (category is null)
        {
            category = new Category { Name = "General" };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        var forum = await _context.Forums.FirstOrDefaultAsync(f => f.Name == "Welcome");

        if (forum is null)
        {
            forum = new Forum
            {
                Name = "Welcome",
                Description = "Forum powitalne",
                CategoryId = category.Id,
            };

            _context.Forums.Add(forum);
            await _context.SaveChangesAsync();
        }

        var thread = await _context.Threads.FirstOrDefaultAsync(t => t.Title == "Witaj na forum");

        if (thread is null)
        {
            thread = new Thread
            {
                Title = "Witaj na forum",
                ForumId = forum.Id,
                AuthorId = admin.Id,
                IsPinned = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            };

            _context.Threads.Add(thread);
            await _context.SaveChangesAsync();
        }

        var postExists = await _context.Posts.AnyAsync(p => p.ThreadId == thread.Id);

        if (!postExists)
        {
            var post = new Post
            {
                Content = "Wiadomość startowa",
                ThreadId = thread.Id,
                AuthorId = admin.Id,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            };

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
        }
    }
}
