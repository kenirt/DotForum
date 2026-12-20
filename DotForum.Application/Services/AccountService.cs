using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;

namespace DotForum.Application.Services;

public class AccountService : IAccountService
{
    private readonly IUserStore _users;
    private readonly IPasswordHasher _hasher;

    public AccountService(IUserStore users, IPasswordHasher hasher)
    {
        _users = users;
        _hasher = hasher;
    }

    public RegisterResult Register(string userName, string email, string password)
    {
        if (_users.FindByUserName(userName) is not null)
            return new RegisterResult(false, "Nazwa użytkownika jest już zajęta.");

        if (_users.FindByEmail(email) is not null)
            return new RegisterResult(false, "Adres e-mail jest już zarejestrowany.");

        var user = new User
        {
            UserName = userName,
            Email = email,
            Role = Roles.User,
        };
        user.PasswordHash = _hasher.Hash(user, password);
        _users.Add(user);

        return new RegisterResult(true, User: user);
    }

    public User? Authenticate(string userNameOrEmail, string password)
    {
        var user = _users.FindByUserNameOrEmail(userNameOrEmail);
        if (user is null)
            return null;
        return _hasher.Verify(user, user.PasswordHash, password) ? user : null;
    }
}
