using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IntercityCarRental.Data;
using IntercityCarRental.Models;
using System.Threading.Tasks;

namespace IntercityCarRental.Controllers
{
    public class CarsController : Controller
    {
        private readonly AppDbContext _db;

        public CarsController(AppDbContext db)
        {
            _db = db;
        }

        // ------------------ Список всех машин ------------------
        public async Task<IActionResult> Index()
        {
            var cars = await _db.Cars.AsNoTracking().ToListAsync();
            return View(cars);
        }

        // ------------------ Просмотр информации об одной машине ------------------
        public async Task<IActionResult> Details(int id)
        {
            var car = await _db.Cars.FirstOrDefaultAsync(c => c.Id == id);
            if (car == null)
                return NotFound();

            return View(car);
        }

        // ------------------ Добавление новой машины ------------------
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Car car)
        {
            if (!ModelState.IsValid)
                return View(car);

            _db.Add(car);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ------------------ Редактирование машины ------------------
        public async Task<IActionResult> Edit(int id)
        {
            var car = await _db.Cars.FindAsync(id);
            if (car == null)
                return NotFound();

            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Car car)
        {
            if (id != car.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(car);

            _db.Update(car);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ------------------ Удаление машины ------------------
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _db.Cars.FindAsync(id);
            if (car == null)
                return NotFound();

            return View(car);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var car = await _db.Cars.FindAsync(id);
            if (car == null)
                return NotFound();

            _db.Cars.Remove(car);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
