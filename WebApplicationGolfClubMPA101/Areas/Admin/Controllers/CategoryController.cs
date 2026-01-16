using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationGolfClubMPA101.Contexts;
using WebApplicationGolfClubMPA101.Models;
using WebApplicationGolfClubMPA101.ViewModels.CategoryViewModels;

namespace WebApplicationGolfClubMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories.Select(x => new CategoryGetVM()
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();  
            return View(categories);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateVM vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }
            Category category = new()
            {
                Name = vm.Name
            };
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if(category is null)
            {
                return NotFound();
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                return NotFound();
            }
            CategoryUpdateVM updateVM = new()
            {
                Id = category.Id,
                Name = category.Name
            };
            return View(updateVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(CategoryUpdateVM vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }
            var isexistCategory = await _context.Categories.FindAsync(vm.Id);
            if(isexistCategory is null)
            {
                return BadRequest();
            }
            isexistCategory.Name = vm.Name;
            _context.Categories.Update(isexistCategory);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
