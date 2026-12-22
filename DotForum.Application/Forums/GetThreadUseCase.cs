using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;

namespace DotForum.Application.Forums;

public class GetThreadUseCase(IForumRepository forums)
{
    private readonly IForumRepository _forums = forums;

    public Task<ForumThread?> ExecuteAsync(
        int threadId,
        CancellationToken cancellationToken = default
    ) => _forums.GetThreadWithPostsAsync(threadId, cancellationToken);
}
