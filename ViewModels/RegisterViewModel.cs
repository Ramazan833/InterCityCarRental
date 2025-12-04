using System.ComponentModel.DataAnnotations;

namespace IntercityCarRental.ViewModels
{
    public class RegisterViewModel
    {
        [Required, Display(Name = "Имя")]
        public string FirstName { get; set; } = "";

        [Required, Display(Name = "Фамилия")]
        public string LastName { get; set; } = "";

        [Required, EmailAddress, Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password), MinLength(6), Display(Name = "Пароль")]
        public string Password { get; set; } = "";

        [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Повторите пароль")]
        public string ConfirmPassword { get; set; } = "";
    }
}
