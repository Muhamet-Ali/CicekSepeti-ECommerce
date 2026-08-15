namespace CicekSepeti.DTOs.Coupon
{
    // Sepette uygulanan kuponun bilgisi: kod, yuzde ve kapsadigi urun id'leri.
    public class AppliedCouponDto
    {
        public string Code { get; set; } = string.Empty;
        public int DiscountPercentage { get; set; }
        public List<int> ProductIds { get; set; } = new();
    }
}
