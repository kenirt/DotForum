using DotForum.Domain.Abstractions;
using DotForum.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotForum.Infrastructure.Data;

public class EfUserRepository : IUserRepository
{
    private readonly ForumDbContext _context;

    public EfUserRepository(ForumDbContext context)
    {
        _context = context;
    }

    public int Count => _context.Users.Count();

    public User? FindById(int id) => _context.Users.FirstOrDefault(u => u.Id == id);

    public User? FindByUserName(string userName) =>
        _context.Users.FirstOrDefault(u => u.Username.ToLower() == userName.ToLower());

    public User? FindByEmail(string email) =>
        _context.Users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());

    public User? FindByUserNameOrEmail(string value) =>
        _context.Users.FirstOrDefault(u =>
            u.Username.ToLower() == value.ToLower() || u.Email.ToLower() == value.ToLower()
        );

    public IReadOnlyList<User> GetAll() => _context.Users.OrderBy(u => u.Id).ToList();

    public User Add(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
        return user;
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
        _context.SaveChanges();
    }

    public bool Remove(int id)
    {
        var user = FindById(id);

        if (user is null)
            return false;

        _context.Users.Remove(user);
        _context.SaveChanges();
        return true;
    }
}
