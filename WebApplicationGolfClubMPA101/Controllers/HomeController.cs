using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationGolfClubMPA101.Contexts;
using WebApplicationGolfClubMPA101.ViewModels.EventViewModels;


namespace WebApplicationGolfClubMPA101.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> IndexAsync()
        {
            var events = await _context.Events.Select(x => new EventGetVM()
            {
                Id = x.Id,
                Date = x.Date,
                CategoryName = x.Category.Name,
                Description = x.Description,
                ImagePath = x.ImagePath,
                Location = x.Location,
                Price = x.Price
            }).ToListAsync();
            return View(events);
        }
    }
}
