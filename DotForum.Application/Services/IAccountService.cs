using DotForum.Domain.Entities;

namespace DotForum.Application.Services;

public record RegisterResult(bool Success, string? Error = null, User? User = null);

public interface IAccountService
{
    RegisterResult Register(string userName, string email, string password);
    User? Authenticate(string userNameOrEmail, string password);
}
