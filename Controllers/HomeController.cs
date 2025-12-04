using Microsoft.AspNetCore.Mvc;
using IntercityCarRental.Data;
using Microsoft.EntityFrameworkCore;

namespace IntercityCarRental.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _context.Cars.AsNoTracking().ToListAsync();
            return View(cars); // передаём список как модель
        }

        public IActionResult Privacy() => View();
    }
}


