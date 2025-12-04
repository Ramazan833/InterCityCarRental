using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using IntercityCarRental.Models;

namespace IntercityCarRental.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Car> Cars { get; set; } = default!;
        public DbSet<City> Cities { get; set; } = default!;
        public DbSet<Booking> Bookings { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // ✅ Добавляем все автомобили
            b.Entity<Car>().HasData(
                new Car { Id = 1, Brand = "Toyota", Model = "Camry", Year = 2021, DailyRate = 18000, PerKmRate = 80, IsAvailable = true, ImageFile = "toyota.jpg" },
                new Car { Id = 2, Brand = "Hyundai", Model = "Tucson", Year = 2020, DailyRate = 20000, PerKmRate = 85, IsAvailable = true, ImageFile = "hunday.jpg" },
                new Car { Id = 3, Brand = "Kia", Model = "Rio", Year = 2022, DailyRate = 14000, PerKmRate = 75, IsAvailable = true, ImageFile = "kia.jpg" },
                new Car { Id = 4, Brand = "BMW", Model = "M5", Year = 2025, DailyRate = 25000, PerKmRate = 500, IsAvailable = true, ImageFile = "bmw.jpg" },
                new Car { Id = 5, Brand = "Mercedes-Benz", Model = "E-Class", Year = 2023, DailyRate = 26000, PerKmRate = 400, IsAvailable = true, ImageFile = "mercedes.jpg" },
                new Car { Id = 6, Brand = "Audi", Model = "A6", Year = 2024, DailyRate = 24000, PerKmRate = 380, IsAvailable = true, ImageFile = "audi.jpg" },
                new Car { Id = 7, Brand = "Chevrolet", Model = "Malibu", Year = 2021, DailyRate = 17000, PerKmRate = 70, IsAvailable = true, ImageFile = "chevrolet.jpg" },
                new Car { Id = 8, Brand = "Honda", Model = "Accord", Year = 2022, DailyRate = 19000, PerKmRate = 90, IsAvailable = true, ImageFile = "honda.jpg" },
                new Car { Id = 9, Brand = "Lexus", Model = "ES 350", Year = 2023, DailyRate = 28000, PerKmRate = 450, IsAvailable = true, ImageFile = "lexus.jpg" },
                new Car { Id = 10, Brand = "Mazda", Model = "6", Year = 2021, DailyRate = 16000, PerKmRate = 80, IsAvailable = true, ImageFile = "mazda.jpg" },
                new Car { Id = 11, Brand = "Nissan", Model = "Altima", Year = 2022, DailyRate = 15000, PerKmRate = 70, IsAvailable = true, ImageFile = "nissan.jpg" },
                new Car { Id = 12, Brand = "Volkswagen", Model = "Passat", Year = 2020, DailyRate = 15500, PerKmRate = 75, IsAvailable = true, ImageFile = "vw.jpg" }
            );
        }
    }
}
