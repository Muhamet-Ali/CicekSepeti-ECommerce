namespace CicekSepeti.Models
{
    // Session'da saklanir, DB'ye yazilmaz. (CLAUDE.md sepet yapisi)
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
