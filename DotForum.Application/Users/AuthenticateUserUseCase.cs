using DotForum.Application.Abstractions;
using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;

namespace DotForum.Application.Users;

public class AuthenticateUserUseCase(IUserRepository users, IPasswordHasher hasher)
{
    private readonly IUserRepository _users = users;
    private readonly IPasswordHasher _hasher = hasher;

    public async Task<User?> ExecuteAsync(
        string userNameOrEmail,
        string password,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _users.FindByUserNameOrEmailAsync(userNameOrEmail, cancellationToken);
        if (user is null)
            return null;

        return _hasher.Verify(user.PasswordHash, password) ? user : null;
    }
}
