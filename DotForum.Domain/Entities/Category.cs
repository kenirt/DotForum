using DotForum.Domain.Common;

namespace DotForum.Domain.Entities
{
    public class Category : Entity<int>
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Forum> Forums { get; set; } = new List<Forum>();
    }
}
