using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppPOS.Data;
using WebAppPOS.Models;

namespace WebAppPOS.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        //Property
        //Action method
        //Constructor

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActonResult Create(string  category_name,IFormFile image, string description)
        {
            if (string.IsNullOrEmpty(category_name))
            {
                ModelState.AddModelError("Description", "Descrition is required");
            }
            if (string.IsNullOrEmpty(description))
            {
                ModelState.AddModelError("Description", "Descrition is required");
            }
            if (!ModelState.IsValid)
            {
                return View();
            }
            //Simple type binding
            var categories = new Category
            {
                CategoryName = category_name,
                Description = description
            };
        }
    }
}
