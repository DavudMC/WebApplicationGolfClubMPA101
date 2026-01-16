namespace WebApplicationGolfClubMPA101.ViewModels.EventViewModels
{
    public class EventGetVM
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public string? Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
