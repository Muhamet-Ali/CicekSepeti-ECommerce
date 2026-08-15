using System.ComponentModel.DataAnnotations;
using CicekSepeti.Models;

namespace CicekSepeti.DTOs.Order
{
    public class OrderCreateDto
    {
        [Required(ErrorMessage = "Ad zorunludur")]
        [StringLength(150, ErrorMessage = "Ad en fazla 150 karakter olabilir")]
        [Display(Name = "Ad Soyad")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur")]
        [Phone(ErrorMessage = "Gecerli bir telefon giriniz")]
        [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir")]
        [Display(Name = "Telefon")]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur")]
        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
        [Display(Name = "Teslimat Adresi")]
        public string ShippingAddress { get; set; } = string.Empty;

        public List<CartItem> CartItems { get; set; } = new();
    }
}
