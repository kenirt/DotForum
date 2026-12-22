using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DotForum.Infrastructure.Data;

public class EfUserRepository(ForumDbContext context) : IUserRepository
{
    private const int SqliteConstraintError = 19;

    private readonly ForumDbContext _context = context;

    public Task<User?> FindByUserNameOrEmailAsync(
        string value,
        CancellationToken cancellationToken = default
    ) =>
        _context.Users.FirstOrDefaultAsync(
            u => u.Username.ToLower() == value.ToLower() || u.Email.ToLower() == value.ToLower(),
            cancellationToken
        );

    public Task<bool> UserNameExistsAsync(
        string userName,
        CancellationToken cancellationToken = default
    ) =>
        _context.Users.AnyAsync(u => u.Username.ToLower() == userName.ToLower(), cancellationToken);

    public Task<bool> EmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default
    ) => _context.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower(), cancellationToken);

    public async Task<bool> TryAddAsync(User user, CancellationToken cancellationToken = default)
    {
        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqliteException { SqliteErrorCode: SqliteConstraintError })
        {
            _context.Entry(user).State = EntityState.Detached;
            return false;
        }
    }
}
