using System.ComponentModel.DataAnnotations;

namespace IntercityCarRental.Models
{
    public class Car
    {
        /// <summary>
        /// Уникальный идентификатор автомобиля
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Марка автомобиля (например, Toyota, BMW)
        /// </summary>
        [Required(ErrorMessage = "Укажите бренд автомобиля")]
        [StringLength(80)]
        public string Brand { get; set; } = string.Empty;

        /// <summary>
        /// Модель автомобиля (например, Camry, M5)
        /// </summary>
        [Required(ErrorMessage = "Укажите модель автомобиля")]
        [StringLength(80)]
        public string Model { get; set; } = string.Empty;

        /// <summary>
        /// Год выпуска
        /// </summary>
        [Range(2000, 2100, ErrorMessage = "Год должен быть в диапазоне 2000–2100")]
        public int Year { get; set; }

        /// <summary>
        /// Стоимость аренды в день (в тенге)
        /// </summary>
        [Range(0, 10000000, ErrorMessage = "Цена за день должна быть положительной")]
        [Display(Name = "Цена за день (тг)")]
        public decimal DailyRate { get; set; }

        /// <summary>
        /// Стоимость аренды за километр (в тенге)
        /// </summary>
        [Range(0, 1000000, ErrorMessage = "Цена за километр должна быть положительной")]
        [Display(Name = "Цена за км (тг)")]
        public decimal PerKmRate { get; set; }

        /// <summary>
        /// Доступен ли автомобиль для аренды
        /// </summary>
        [Display(Name = "Доступен")]
        public bool IsAvailable { get; set; } = true;

        /// <summary>
        /// Имя файла изображения (например, "toyota.jpg")
        /// </summary>
        [StringLength(200)]
        [Display(Name = "Фото автомобиля")]
        public string? ImageFile { get; set; }
    }
}
