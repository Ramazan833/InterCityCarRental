using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using IntercityCarRental.Data;
using IntercityCarRental.Models;

namespace IntercityCarRental.Controllers;

public class BookingsController(AppDbContext db, IConfiguration cfg) : Controller
{
    private decimal BasePricePerKm => cfg.GetValue<decimal>("Pricing:PricePerKm", 80m);

    // GET: /Bookings
    public async Task<IActionResult> Index()
    {
        var list = await db.Bookings
            .Include(b => b.Car)
            .Include(b => b.PickupCity)
            .Include(b => b.DropoffCity)
            .OrderByDescending(b => b.Id)
            .ToListAsync();

        return View(list);
    }

    // GET: /Bookings/Create
    public async Task<IActionResult> Create()
    {
        await FillSelects();
        return View(new Booking { StartDate = DateTime.Today, Days = 1, DistanceKm = 100 });
    }

    [HttpPost]
    public async Task<IActionResult> Create(Booking booking)
    {
        await FillSelects();

        if (!ModelState.IsValid) return View(booking);

        var car = await db.Cars.FindAsync(booking.CarId);
        if (car is null || !car.IsAvailable)
        {
            ModelState.AddModelError(nameof(booking.CarId), "Машина недоступна");
            return View(booking);
        }

        // Формула цены: (PerKmRate (или базовая) * DistanceKm) + DailyRate * Days
        var perKm = car.PerKmRate > 0 ? car.PerKmRate : BasePricePerKm;
        booking.TotalPrice = perKm * booking.DistanceKm + car.DailyRate * booking.Days;
        booking.Status = "Confirmed";

        db.Bookings.Add(booking);

        // На время — помечаем авто недоступным
        car.IsAvailable = false;
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Bookings/Cancel/5
    public async Task<IActionResult> Cancel(int id)
    {
        var b = await db.Bookings.Include(x => x.Car).FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NotFound();
        b.Status = "Cancelled";
        if (b.Car is not null) b.Car.IsAvailable = true;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task FillSelects()
    {
        ViewBag.Cars = new SelectList(await db.Cars.Where(c => c.IsAvailable).ToListAsync(), "Id", "Model");
        ViewBag.Cities = new SelectList(await db.Cities.ToListAsync(), "Id", "Name");
    }
}
