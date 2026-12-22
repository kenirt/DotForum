using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotForum.Infrastructure.Data;

public class EfForumRepository(ForumDbContext context) : IForumRepository
{
    private readonly ForumDbContext _context = context;

    public async Task<IReadOnlyList<Forum>> GetForumsWithThreadsAsync(
        CancellationToken cancellationToken = default
    ) =>
        await _context
            .Forums.AsNoTracking()
            .Include(f => f.Category)
            .Include(f =>
                f.Threads.OrderByDescending(t => t.IsPinned).ThenByDescending(t => t.CreatedAt)
            )
                .ThenInclude(t => t.Author)
            .OrderBy(f => f.CategoryId)
            .ThenBy(f => f.Id)
            .ToListAsync(cancellationToken);

    public Task<bool> ForumExistsAsync(
        int forumId,
        CancellationToken cancellationToken = default
    ) => _context.Forums.AnyAsync(f => f.Id == forumId, cancellationToken);

    public Task<ForumThread?> GetThreadWithPostsAsync(
        int threadId,
        CancellationToken cancellationToken = default
    ) =>
        _context
            .Threads.AsNoTracking()
            .Include(t => t.Forum)
            .Include(t => t.Posts.OrderBy(p => p.CreatedAt))
                .ThenInclude(p => p.Author)
            .FirstOrDefaultAsync(t => t.Id == threadId, cancellationToken);

    public Task<bool> ThreadExistsAsync(
        int threadId,
        CancellationToken cancellationToken = default
    ) => _context.Threads.AnyAsync(t => t.Id == threadId, cancellationToken);

    public async Task AddThreadAsync(
        ForumThread thread,
        CancellationToken cancellationToken = default
    )
    {
        _context.Threads.Add(thread);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddPostAsync(Post post, CancellationToken cancellationToken = default)
    {
        _context.Posts.Add(post);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
