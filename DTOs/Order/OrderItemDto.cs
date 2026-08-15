namespace CicekSepeti.DTOs.Order
{
    // Siparis detayindaki tek urun satiri
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;  // Satir tutari
    }
}
