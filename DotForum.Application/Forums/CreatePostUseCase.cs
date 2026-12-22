using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;

namespace DotForum.Application.Forums;

public class CreatePostUseCase(IForumRepository forums, IUserRepository users)
{
    private readonly IForumRepository _forums = forums;
    private readonly IUserRepository _users = users;

    public async Task<CreateResult> ExecuteAsync(
        int threadId,
        int authorId,
        string content,
        CancellationToken cancellationToken = default
    )
    {
        if (!await _forums.ThreadExistsAsync(threadId, cancellationToken))
            return CreateResult.Fail("Wątek nie istnieje.");

        if (!await _users.ExistsAsync(authorId, cancellationToken))
            return CreateResult.Fail("Twoje konto nie istnieje. Zaloguj się ponownie.");

        var post = new Post
        {
            ThreadId = threadId,
            AuthorId = authorId,
            Content = content.Trim(),
            CreatedAt = DateTime.UtcNow,
        };

        await _forums.AddPostAsync(post, cancellationToken);

        return CreateResult.Ok(post.Id);
    }
}
