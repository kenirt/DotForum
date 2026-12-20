using DotForum.Domain.Entities;

namespace DotForum.Domain.Abstractions;

public interface IPasswordHasher
{
    string Hash(User user, string password);
    bool Verify(User user, string hash, string password);
}
