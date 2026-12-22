using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;

namespace DotForum.Application.Forums;

public class CreateThreadUseCase(IForumRepository forums, IUserRepository users)
{
    private readonly IForumRepository _forums = forums;
    private readonly IUserRepository _users = users;

    public async Task<CreateResult> ExecuteAsync(
        int forumId,
        int authorId,
        string title,
        string content,
        bool isPinned,
        CancellationToken cancellationToken = default
    )
    {
        if (!await _forums.ForumExistsAsync(forumId, cancellationToken))
            return CreateResult.Fail("Wybrane forum nie istnieje.");

        if (!await _users.ExistsAsync(authorId, cancellationToken))
            return CreateResult.Fail("Twoje konto nie istnieje. Zaloguj się ponownie.");

        var now = DateTime.UtcNow;
        var thread = new ForumThread
        {
            ForumId = forumId,
            AuthorId = authorId,
            Title = title.Trim(),
            IsPinned = isPinned,
            CreatedAt = now,
        };
        thread.Posts.Add(
            new Post
            {
                AuthorId = authorId,
                Content = content.Trim(),
                CreatedAt = now,
            }
        );

        await _forums.AddThreadAsync(thread, cancellationToken);

        return CreateResult.Ok(thread.Id);
    }
}
