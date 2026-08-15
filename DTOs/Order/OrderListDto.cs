using CicekSepeti.Models;

namespace CicekSepeti.DTOs.Order
{
    // Siparis listeleme sayfasi icin hafif DTO
    public class OrderListDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string? UserEmail { get; set; }   // Uye siparisiyse kullanicinin email'i; misafirde null
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }
        public string StatusText { get; set; } = string.Empty;  // Turkce etiket
        public int ItemCount { get; set; }                       // Kalem sayisi
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
