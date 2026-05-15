
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewProject.Data;
using NewProject.ViewModels;

namespace NewProject.Controllers;

public class HomeController : Controller
{

    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
        
    }

    public async Task <IActionResult> Index()
    {

        var sliders = await _context.Sliders.ToListAsync();
        var categoris = await _context.Categories.ToListAsync();
        var produtcts = await _context.Products.ToListAsync();

        HomeVM homeVM = new HomeVM
        {
            Sliders = sliders,
            Categories = categoris,
            Products = produtcts,

        };

        return View(homeVM);
    }
}
