using DotForum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Thread = DotForum.Domain.Entities.Thread;

namespace DotForum.Infrastructure.Data;

public class ForumDbContext : DbContext
{
    public ForumDbContext(DbContextOptions<ForumDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Forum> Forums => Set<Forum>();
    public DbSet<Thread> Threads => Set<Thread>();
    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Username).HasMaxLength(30).IsRequired();
            e.Property(u => u.Email).HasMaxLength(100).IsRequired();
            e.Property(u => u.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Forum>(e =>
        {
            e.Property(f => f.Name).HasMaxLength(100).IsRequired();
            e.HasOne(f => f.Category)
                .WithMany(c => c.Forums)
                .HasForeignKey(f => f.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Thread>(e =>
        {
            e.Property(t => t.Title).HasMaxLength(200).IsRequired();
            e.HasOne(t => t.Forum)
                .WithMany(f => f.Threads)
                .HasForeignKey(t => t.ForumId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(t => t.Author)
                .WithMany(u => u.Threads)
                .HasForeignKey(t => t.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Post>(e =>
        {
            e.Property(p => p.Content).IsRequired();
            e.HasOne(p => p.Thread)
                .WithMany(t => t.Posts)
                .HasForeignKey(p => p.ThreadId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.Author)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
