using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplicationGolfClubMPA101.Contexts;
using WebApplicationGolfClubMPA101.Helpers;
using WebApplicationGolfClubMPA101.Models;
using WebApplicationGolfClubMPA101.ViewModels.EventViewModels;

namespace WebApplicationGolfClubMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EventController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;

        public EventController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "images");
        }

        public async Task<IActionResult> Index()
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
        public async Task<IActionResult> Create()
        {
            await _SendCategoriesWithViewBag();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(EventCreateVM vm)
        {
            if(!ModelState.IsValid)
            {
                await _SendCategoriesWithViewBag();
                return View(vm);
            }
            var categories = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);
            if(!categories)
            {
                ModelState.AddModelError("CategoryId", "Bele bir category movcud deyil.");
                await _SendCategoriesWithViewBag();
                return View(vm);
            }
            if(!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("image", "Bura sadece image tipinde data daxil ede bilersiniz");
                await _SendCategoriesWithViewBag();
                return View(vm);
            }
            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("image", "Bura sadece max 2mb-liq image tipinde data daxil ede bilersiniz");
                await _SendCategoriesWithViewBag();
                return View(vm);
            }
            string uniqueImageName = await vm.Image.FileUploadAsync(_folderPath);
            Event @event = new()
            {
                Date = vm.Date,
                CategoryId = vm.CategoryId,
                Description = vm.Description,
                Location = vm.Location,
                Price = vm.Price,
                ImagePath = uniqueImageName
            };
            await _context.Events.AddAsync(@event);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var @event = await _context.Events.FindAsync(id);
            if(@event is null)
            {
                return NotFound();
            }
            _context.Events.Remove(@event);
            await _context.SaveChangesAsync();
            string deletedImagePath = Path.Combine(_folderPath, @event.ImagePath);
            ExtensionMethods.DeleteFile(deletedImagePath);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int id)
        {
            var @event = await _context.Events.FindAsync(id);
            if (@event is null)
            {
                return NotFound();
            }
            EventUpdateVM updateVM = new()
            {
                Id = @event.Id,
                CategoryId = @event.CategoryId,
                Date = @event.Date,
                Location = @event.Location,
                Description = @event.Description,
                Price = @event.Price
            };
            await _SendCategoriesWithViewBag();
            return View(updateVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(EventUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await _SendCategoriesWithViewBag();
                return View(vm);
            }
            var categories = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);
            if (!categories)
            {
                ModelState.AddModelError("CategoryId", "Bele bir category movcud deyil.");
                await _SendCategoriesWithViewBag();
                return View(vm);
            }
            if (!vm.Image?.CheckType("image") ?? false)
            {
                ModelState.AddModelError("image", "Bura sadece image tipinde data daxil ede bilersiniz");
                await _SendCategoriesWithViewBag();
                return View(vm);
            }
            if (!vm.Image?.CheckSize(2) ?? false)
            {
                ModelState.AddModelError("image", "Bura sadece max 2mb-liq image tipinde data daxil ede bilersiniz");
                await _SendCategoriesWithViewBag();
                return View(vm);
            }
            var isexistEvent = await _context.Events.FindAsync(vm.Id);
            if(isexistEvent is null)
            {
                return BadRequest();
            }
            isexistEvent.Price = vm.Price;
            isexistEvent.Location = vm.Location;
            isexistEvent.CategoryId = vm.CategoryId;
            isexistEvent.Date = vm.Date;
            isexistEvent.Description = vm.Description;
            if(vm.Image is { })
            {
                string newImagePath = await vm.Image.FileUploadAsync(_folderPath);
                string oldImagePath = Path.Combine(_folderPath, isexistEvent.ImagePath);
                ExtensionMethods.DeleteFile(oldImagePath);
                isexistEvent.ImagePath = newImagePath;
            }
            _context.Events.Update(isexistEvent);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        private async Task _SendCategoriesWithViewBag()
        {
            var categories = await _context.Categories.Select(x => new SelectListItem()
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToListAsync();
            ViewBag.Categories = categories;
        }
    }
}
