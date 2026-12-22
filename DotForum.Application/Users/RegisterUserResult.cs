namespace DotForum.Application.Users;

public record RegisterUserResult(bool Success, string? Error = null)
{
    public static RegisterUserResult Ok() => new(true);

    public static RegisterUserResult Fail(string error) => new(false, error);
}
