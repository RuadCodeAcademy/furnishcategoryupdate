using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewProject.Areas.Admin.ViewModels.Category;
using NewProject.Areas.Admin.ViewModels.Slider;
using NewProject.Data;
using NewProject.Models;
using System;

namespace NewProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        readonly IWebHostEnvironment _env;
        readonly IHttpContextAccessor _accessor;


        public SliderController(AppDbContext context, IWebHostEnvironment env, IHttpContextAccessor accessor)
        {
            _context = context;
            _env = env;
            _accessor = accessor;
        }

        public IActionResult Index()
        {
            return View(_context.Sliders.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(SliderCreateVM vm)
        {
            var filename = FileUpload(vm.ImageVM, _env.WebRootPath, "images/slider");
            var url = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/slider/{filename}";
            var slider = new Slider()
            {
                Name = vm.NameVM,
                Info = vm.InfoVM,
                Image = url,
                //Image = vm.ImageVM,
                Description = vm.DescriptionVM,
                Price = vm.PriceVM,
            };
            await _context.Sliders.AddAsync(slider);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private string FileUpload(IFormFile file, string root, string path)
        {
            var filename = $"{Guid.NewGuid()}{file.FileName}";
            var fullpath = Path.Combine(root, path, filename);
            var stream = new FileStream(fullpath, FileMode.Create);
            file.CopyTo(stream);
            return filename;
        }


        public async Task<IActionResult> Update(int? id)
        {
            if (id is null || id<1) return BadRequest();
            Slider? existSlider = await _context.Sliders.FirstOrDefaultAsync(s => s.Id==id);


            if (existSlider is null) return NotFound();

            SliderCreateVM sliderCreateVM = new()
            {
                NameVM=existSlider.Name,
                InfoVM = existSlider.Info,
                ImageVM = existSlider.Image,
                DescriptionVM = existSlider.Description,
                PriceVM = existSlider.Price,


            };

            return View(sliderCreateVM);
        }



        [HttpPost]
        public async Task<IActionResult> Update(int? id, SliderCreateVM vm)
        {
            if (id is null || id<1) return BadRequest();
            Slider? existSlider = await _context.Sliders.FirstOrDefaultAsync(s => s.Id==id);


            if (existSlider is null) return NotFound();

            existSlider.Name =vm.NameVM;
            existSlider.Info =vm.InfoVM;
            existSlider.Image =vm.ImageVM;
            existSlider.Description =vm.DescriptionVM;
            existSlider.Price =vm.PriceVM;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


    }


}
