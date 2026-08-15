namespace CicekSepeti.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;     // Ad (zorunlu)
        public string CustomerPhone { get; set; } = string.Empty;    // Telefon (zorunlu)
        public string ShippingAddress { get; set; } = string.Empty;  // Adres (zorunlu)
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }

        // Siparisi veren kullanici (AspNetUsers.Id). Misafir sipariste null kalir.
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
