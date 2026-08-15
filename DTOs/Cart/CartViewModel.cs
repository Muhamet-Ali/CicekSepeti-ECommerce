namespace CicekSepeti.DTOs.Cart
{
    // Sepet sayfasi icin hesaplanmis gorunum modeli (indirim dahil)
    public class CartViewModel
    {
        public List<CartLineDto> Items { get; set; } = new();
        public decimal Subtotal { get; set; }            // indirimsiz ara toplam

        public string? AppliedCouponCode { get; set; }   // uygulanan kupon (yoksa null)
        public int CouponPercentage { get; set; }         // kuponun yuzdesi
        public decimal Discount { get; set; }             // toplam indirim tutari
        public decimal Total { get; set; }                // Subtotal - Discount

        public int TotalCount { get; set; }               // toplam urun adedi
    }

    // Sepetteki tek satir (urun + bu urune indirim uygulandi mi)
    public class CartLineDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }            // UnitPrice * Quantity (indirimsiz)
        public bool CouponApplied { get; set; }           // bu urun kuponun kapsaminda mi
        public decimal LineDiscount { get; set; }         // bu satira dusen indirim
        public List<CartCouponHintDto> AvailableCoupons { get; set; } = new();
    }

    public class CartCouponHintDto
    {
        public string Code { get; set; } = string.Empty;
        public int DiscountPercentage { get; set; }
    }
}
