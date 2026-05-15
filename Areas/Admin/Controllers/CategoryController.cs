using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewProject.Areas.Admin.ViewModels.Category;
using NewProject.Data;
using NewProject.Models;
using System.Threading.Tasks;

namespace NewProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Category> categories = await _context.Categories.ToListAsync();
            return View(categories);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateVM vm)
        {
            var category = new Category()
            {
                Name = vm.NameVM
            };
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null || id<1) return BadRequest();
            Category? existCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Id==id);


            if (existCategory is null) return NotFound();

            CategoryCreateVM categoryCreateVM = new()
            {
                NameVM=existCategory.Name
            };

            return View(categoryCreateVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int?id,CategoryCreateVM vm)
        {
            if (id is null || id<1) return BadRequest();
            Category? existCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Id==id);


            if (existCategory is null) return NotFound();

            existCategory.Name=vm.NameVM;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id < 1) return BadRequest();
            Category? category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (category is null) return BadRequest();

            _context.Remove(category);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null || id < 1) return BadRequest();
            Category? category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (category is null) return BadRequest();

   

            return View(category);

        }




    }
}
