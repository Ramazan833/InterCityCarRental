using Microsoft.AspNetCore.Mvc;
using IntercityCarRental.Data;
using Microsoft.EntityFrameworkCore;

namespace IntercityCarRental.Controllers;

public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var cars = await _context.Cars.ToListAsync();
        var bookings = await _context.Bookings
            .Include(b => b.Car)
            .Include(b => b.PickupCity)
            .Include(b => b.DropoffCity)
            .ToListAsync();

        ViewBag.Cars = cars;
        ViewBag.Bookings = bookings;

        return View();
    }
}
