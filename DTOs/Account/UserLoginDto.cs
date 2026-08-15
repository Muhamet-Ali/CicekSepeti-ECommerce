using System.ComponentModel.DataAnnotations;

namespace CicekSepeti.DTOs.Account
{
    public class UserLoginDto
    {
        [Required(ErrorMessage = "E-posta zorunludur")]
        [EmailAddress(ErrorMessage = "Gecerli bir e-posta giriniz")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sifre zorunludur")]
        [DataType(DataType.Password)]
        [Display(Name = "Sifre")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni hatirla")]
        public bool RememberMe { get; set; }
    }
}
