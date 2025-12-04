using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntercityCarRental.Models;

public class Booking
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string CustomerName { get; set; } = default!;

    [Required, Phone, StringLength(30)]
    public string Phone { get; set; } = default!;

    [Required]
    public int CarId { get; set; }
    public Car? Car { get; set; }

    [Required]
    public int PickupCityId { get; set; }
    public City? PickupCity { get; set; }

    [Required]
    public int DropoffCityId { get; set; }
    public City? DropoffCity { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Range(1, 60)]
    public int Days { get; set; } = 1;

    [Range(1, 10000)]
    public int DistanceKm { get; set; } // для простоты вводим вручную

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Pending"; // Pending/Confirmed/Cancelled
}
