using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;

namespace DotForum.Application.Forums;

public class GetForumsUseCase(IForumRepository forums)
{
    private readonly IForumRepository _forums = forums;

    public Task<IReadOnlyList<Forum>> ExecuteAsync(CancellationToken cancellationToken = default) =>
        _forums.GetForumsWithThreadsAsync(cancellationToken);
}
