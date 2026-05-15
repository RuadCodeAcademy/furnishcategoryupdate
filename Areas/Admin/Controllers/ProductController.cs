using Microsoft.AspNetCore.Mvc;
using NewProject.Data;

namespace NewProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context=context;
        }

        public IActionResult Index()
        {
            return View(_context.Products.ToList());
        }
    }
}
