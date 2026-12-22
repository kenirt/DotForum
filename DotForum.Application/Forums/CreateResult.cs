namespace DotForum.Application.Forums;

public record CreateResult(bool Success, int Id = 0, string? Error = null)
{
    public static CreateResult Ok(int id) => new(true, id);

    public static CreateResult Fail(string error) => new(false, Error: error);
}
