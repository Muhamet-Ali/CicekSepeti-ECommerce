using CicekSepeti.Models;

namespace CicekSepeti.DTOs.Order
{
    // Tek siparis detayi (musteri bilgisi + urun kalemleri)
    public class OrderDetailDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }   // Sahiplik kontrolu icin (musteri kendi siparisini mi goruyor)
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string? UserEmail { get; set; }   // Uye siparisiyse kullanicinin email'i; misafirde null
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }
        public string StatusText { get; set; } = string.Empty;

        public List<OrderItemDto> Items { get; set; } = new();
    }
}
