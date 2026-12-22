using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotForum.Infrastructure.Data;

public class EfUserRepository(ForumDbContext context) : IUserRepository
{
    private readonly ForumDbContext _context = context;

    public Task<User?> FindByUserNameOrEmailAsync(
        string value,
        CancellationToken cancellationToken = default
    ) =>
        _context.Users.FirstOrDefaultAsync(
            u => u.Username.ToLower() == value.ToLower() || u.Email.ToLower() == value.ToLower(),
            cancellationToken
        );

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Users.AnyAsync(u => u.Id == id, cancellationToken);

    public Task<bool> UserNameExistsAsync(
        string userName,
        CancellationToken cancellationToken = default
    ) =>
        _context.Users.AnyAsync(u => u.Username.ToLower() == userName.ToLower(), cancellationToken);

    public Task<bool> EmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default
    ) => _context.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower(), cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
