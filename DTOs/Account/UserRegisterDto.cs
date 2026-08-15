using System.ComponentModel.DataAnnotations;

namespace CicekSepeti.DTOs.Account
{
    public class UserRegisterDto
    {
        [Required(ErrorMessage = "E-posta zorunludur")]
        [EmailAddress(ErrorMessage = "Gecerli bir e-posta giriniz")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sifre zorunludur")]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Sifre en az 4 karakter olmalidir")]
        [DataType(DataType.Password)]
        [Display(Name = "Sifre")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sifre tekrari zorunludur")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Sifreler eslesmiyor")]
        [Display(Name = "Sifre Tekrar")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
