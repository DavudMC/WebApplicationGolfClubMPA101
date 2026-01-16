using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationGolfClubMPA101.ViewModels.EventViewModels
{
    public class EventUpdateVM
    {
        public int Id { get; set; }
        [Required]
        public DateOnly Date { get; set; }
        [MaxLength(1024), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        public IFormFile? Image { get; set; }
        [Required, MaxLength(1024), MinLength(3)]
        public string Location { get; set; } = string.Empty;
        [Required, Precision(10, 2)]
        public decimal Price { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
