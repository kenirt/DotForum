using System.Collections.Concurrent;
using DotForum.Domain.Abstractions;
using DotForum.Domain.Common;
using DotForum.Domain.Entities;

namespace DotForum.Infrastructure.InMemory;

public class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private int _nextId = 0;

    public int Count => _users.Count;

    public User? FindById(int id) => _users.TryGetValue(id, out var u) ? u : null;

    public User? FindByUserName(string userName) =>
        _users.Values.FirstOrDefault(u =>
            string.Equals(u.Username, userName, StringComparison.OrdinalIgnoreCase)
        );

    public User? FindByEmail(string email) =>
        _users.Values.FirstOrDefault(u =>
            string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)
        );

    public User? FindByUserNameOrEmail(string value) =>
        _users.Values.FirstOrDefault(u =>
            string.Equals(u.Username, value, StringComparison.OrdinalIgnoreCase)
            || string.Equals(u.Email, value, StringComparison.OrdinalIgnoreCase)
        );

    public IReadOnlyList<User> GetAll() => _users.Values.OrderBy(u => u.Id).ToList();

    public User Add(User user)
    {
        var id = Interlocked.Increment(ref _nextId);
        user.AssignId(id);
        _users[id] = user;
        return user;
    }

    public void Update(User user)
    {
        if (_users.ContainsKey(user.Id))
        {
            _users[user.Id] = user;
        }
    }

    public bool Remove(int id) => _users.TryRemove(id, out _);
}
