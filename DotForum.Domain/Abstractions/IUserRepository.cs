using DotForum.Domain.Entities;

namespace DotForum.Domain.Abstractions;

public interface IUserRepository
{
    Task<User?> FindByUserNameOrEmailAsync(
        string value,
        CancellationToken cancellationToken = default
    );

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    Task AddAsync(User user, CancellationToken cancellationToken = default);
}
