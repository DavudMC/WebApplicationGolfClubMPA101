using WebApplicationGolfClubMPA101.Models.Common;

namespace WebApplicationGolfClubMPA101.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Event> Events { get; set; } = [];
    }
}
