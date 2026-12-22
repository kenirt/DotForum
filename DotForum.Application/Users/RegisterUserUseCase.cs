using DotForum.Application.Abstractions;
using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;

namespace DotForum.Application.Users;

public class RegisterUserUseCase(IUserRepository users, IPasswordHasher hasher)
{
    private readonly IUserRepository _users = users;
    private readonly IPasswordHasher _hasher = hasher;

    public async Task<RegisterUserResult> ExecuteAsync(
        string userName,
        string email,
        string password,
        CancellationToken cancellationToken = default
    )
    {
        if (await _users.UserNameExistsAsync(userName, cancellationToken))
            return RegisterUserResult.Fail("Nazwa użytkownika jest już zajęta.");

        if (await _users.EmailExistsAsync(email, cancellationToken))
            return RegisterUserResult.Fail("Adres e-mail jest już zarejestrowany.");

        var user = new User
        {
            Username = userName,
            Email = email,
            Role = Roles.User,
            PasswordHash = _hasher.Hash(password),
        };

        if (!await _users.TryAddAsync(user, cancellationToken))
            return RegisterUserResult.Fail("Nazwa użytkownika lub adres e-mail jest już zajęty.");

        return RegisterUserResult.Ok();
    }
}
