using DotForum.Domain.Entities;

namespace DotForum.Domain.Abstractions;

public interface IUserRepository
{
    User? FindById(int id);
    User? FindByUserName(string userName);
    User? FindByEmail(string email);
    User? FindByUserNameOrEmail(string value);
    IReadOnlyList<User> GetAll();
    User Add(User user);
    void Update(User user);
    bool Remove(int id);
    int Count { get; }
}
