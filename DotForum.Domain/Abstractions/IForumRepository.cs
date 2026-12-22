using DotForum.Domain.Entities;

namespace DotForum.Domain.Abstractions;

public interface IForumRepository
{
    Task<IReadOnlyList<Forum>> GetForumsWithThreadsAsync(
        CancellationToken cancellationToken = default
    );

    Task<bool> ForumExistsAsync(int forumId, CancellationToken cancellationToken = default);

    Task<ForumThread?> GetThreadWithPostsAsync(
        int threadId,
        CancellationToken cancellationToken = default
    );

    Task<bool> ThreadExistsAsync(int threadId, CancellationToken cancellationToken = default);

    Task AddThreadAsync(ForumThread thread, CancellationToken cancellationToken = default);

    Task AddPostAsync(Post post, CancellationToken cancellationToken = default);
}
