using System.ComponentModel.DataAnnotations;
using CicekSepeti.Models;

namespace CicekSepeti.DTOs.Order
{
    // Sadece siparis durumunu guncellemek icin
    public class OrderStatusUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Durum secilmelidir")]
        [Display(Name = "Siparis Durumu")]
        public OrderStatus Status { get; set; }
    }
}
