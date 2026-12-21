namespace DotForum.Domain.Common;

public abstract class Entity<TId>
    where TId : notnull
{
    public TId Id { get; protected set; } = default!;

    internal void AssignId(TId id)
    {
        Id = id;
    }
}
