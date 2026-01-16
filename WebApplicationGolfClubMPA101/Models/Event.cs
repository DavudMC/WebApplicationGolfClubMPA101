using WebApplicationGolfClubMPA101.Models.Common;

namespace WebApplicationGolfClubMPA101.Models
{
    public class Event : BaseEntity
    {
        public DateOnly Date { get; set; }
        public string? Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
