using System.ComponentModel.DataAnnotations;

namespace IntercityCarRental.Models;

public class City
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = default!;
}
